using Domain.Entities;
using Domain.Exceptions;
using Domain.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Service.Abstraction;
using Shared.DTOs.AI;
using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using System.Net.Http;

namespace Services.Implementations
{
    public class AIService : IAIService
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiKey;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<AIService> _logger;
        private readonly ICacheService _cacheService;

        private const string GeminiModel = "gemini-2.5-flash";
        private const string GeminiBaseUrl = "https://generativelanguage.googleapis.com/v1beta/models";

        public AIService(
            HttpClient httpClient,
            IConfiguration configuration,
            IUnitOfWork unitOfWork,
            ILogger<AIService> logger,
            ICacheService cacheService)
        {
            _httpClient = httpClient;
            _apiKey = configuration["GoogleAI:ApiKey"] ?? throw new InvalidOperationException("GoogleAI:ApiKey is not configured.");
            _unitOfWork = unitOfWork;
            _logger = logger;
            _cacheService = cacheService;
        }

        // ==========================================
        // 1. POST /api/AI/analyze-beneficiary-case
        // ==========================================
        public async Task<AIAnalysisResponseDto> AnalyzeBeneficiaryRequestAsync(string caseDescription)
        {
            var systemPrompt = "أنت خبير اجتماعي وطبي. حلل حالة طلب الدعم التالية وقيمها بناءً على الاحتياج الحقيقي والسرعة المطلوبة.\nأرجع النتيجة بصيغة JSON فقط: {\"Summary\": \"...\", \"Analysis\": \"...\", \"RiskScore\": 0-100, \"UrgencyLevel\": \"Low/Medium/High/Emergency\", \"SuggestedActions\": [\"...\"], \"IsFake\": false}";
            var userPrompt = $"تفاصيل الحالة:\n{caseDescription}";

            try
            {
                var rawResult = await CallGeminiJsonAsync(userPrompt, systemPrompt);
                var result = SafeDeserialize<AIAnalysisResponseDto>(rawResult);
                return result ?? new AIAnalysisResponseDto { Summary = "تعذر التحليل" };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to analyze beneficiary case.");
                return new AIAnalysisResponseDto
                {
                    Summary = "تعذّر الاتصال بخدمة الذكاء الاصطناعي.",
                    RiskScore = 50,
                    SuggestedActions = new List<string> { "يرجى إعادة المحاولة لاحقاً" }
                };
            }
        }

        // ==========================================
        // Helper: Create Conversation (needed for Chat)
        // ==========================================
        public async Task<int> CreateConversationAsync(string userId, string title)
        {
            var conversation = new Conversation
            {
                UserId = userId,
                Title = string.IsNullOrWhiteSpace(title) ? "محادثة جديدة" : title,
                CreatedAt = DateTime.UtcNow
            };
            await _unitOfWork.Repository<Conversation, int>().AddAsync(conversation);
            await _unitOfWork.CompleteAsync();
            return conversation.Id;
        }

        // ==========================================
        // 3. GET /api/AI/chat/history/{conversationId}
        // ==========================================
        public async Task<List<ChatMessageDto>> GetConversationHistoryAsync(int conversationId, string userId)
        {
            var conversation = await _unitOfWork.Repository<Conversation, int>().GetByIdAsync(conversationId);
            if (conversation == null) throw new NotFoundException("المحادثة غير موجودة.");
            if (conversation.UserId != userId) throw new ForbiddenException("غير مسموح لك بالوصول إلى هذه المحادثة.");

            var messages = await _unitOfWork.Repository<ChatMessage, int>().GetTable()
                .Where(m => m.ConversationId == conversationId)
                .OrderBy(m => m.Timestamp)
                .ToListAsync();

            return messages.Select(m => new ChatMessageDto { Sender = m.Sender, Content = m.Content, Timestamp = m.Timestamp }).ToList();
        }

        // ==========================================
        // 4. POST /api/AI/chat
        // ==========================================
        public async Task<string> GetChatResponseAsync(int conversationId, string userMessage)
        {
            var conversation = await _unitOfWork.Repository<Conversation, int>().GetTable()
                .Include(c => c.User)
                .FirstOrDefaultAsync(c => c.Id == conversationId);

            if (conversation == null) throw new NotFoundException("المحادثة غير موجودة.");

            // Rate limiting
            var rateLimitKey = $"RateLimit_AI_Chat_{conversation.UserId}";
            int currentCount = 0;
            try { currentCount = await _cacheService.GetAsync<int?>(rateLimitKey) ?? 0; } catch { }
            if (currentCount >= 10) throw new BadRequestException("لقد تجاوزت الحد المسموح به من الطلبات. يرجى الانتظار دقيقة.");
            try { await _cacheService.SetAsync(rateLimitKey, currentCount + 1, TimeSpan.FromMinutes(1)); } catch { }

            await _unitOfWork.Repository<ChatMessage, int>().AddAsync(new ChatMessage
            {
                ConversationId = conversationId,
                Sender = "User",
                Content = userMessage,
                Timestamp = DateTime.UtcNow
            });
            await _unitOfWork.CompleteAsync();

            var platformContext = await BuildPlatformContextAsync(conversation.UserId);

            var rawHistory = await _unitOfWork.Repository<ChatMessage, int>().GetTable()
                .Where(m => m.ConversationId == conversationId)
                .OrderByDescending(m => m.Timestamp)
                .Take(10)
                .OrderBy(m => m.Timestamp)
                .ToListAsync();

            var historyToProcess = rawHistory.SkipWhile(m => m.Sender != "User").ToList();

            var chatContents = new List<object>();
            string currentRole = null;
            string combinedText = "";

            foreach (var m in historyToProcess)
            {
                var role = m.Sender == "User" ? "user" : "model";
                if (currentRole != role)
                {
                    if (currentRole != null)
                        chatContents.Add(new { role = currentRole, parts = new[] { new { text = combinedText.Trim() } } });

                    currentRole = role;
                    combinedText = m.Content + "\n";
                }
                else
                {
                    combinedText += m.Content + "\n";
                }
            }

            if (currentRole != null)
            {
                chatContents.Add(new { role = currentRole, parts = new[] { new { text = combinedText.Trim() } } });
            }

            var systemInstruction = "أنت 'مساعد كافل الذكي' في منصة الخير الخيرية. مهمتك مساعدة المتبرعين والمتطوعين والمستفيدين بكل ود ووضوح. لا تفصح عن بيانات شخصية أو مالية حساسة.\n" +
                                    $"إحصائيات المنصة الحالية:\n{platformContext}";

            string responseText;
            try
            {
                responseText = await CallGeminiChatAsync(chatContents, systemInstruction);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Gemini chat failed for conversation {ConversationId}", conversationId);
                responseText = "عذراً، لم أتمكن من معالجة طلبك حالياً. يرجى المحاولة بعد قليل.";
            }

            if (responseText != "عذراً، لم أتمكن من معالجة طلبك حالياً. يرجى المحاولة بعد قليل.")
            {
                await _unitOfWork.Repository<ChatMessage, int>().AddAsync(new ChatMessage
                {
                    ConversationId = conversationId,
                    Sender = "Assistant",
                    Content = responseText,
                    Timestamp = DateTime.UtcNow
                });
                await _unitOfWork.CompleteAsync();
            }

            return responseText;
        }

        // ==========================================
        // Private Helpers
        // ==========================================
        private async Task<string> BuildPlatformContextAsync(string userId)
        {
            try
            {
                var totalDonations = await _unitOfWork.Repository<Donation, int>().GetTable().Where(d => d.Status == "Success").SumAsync(d => (decimal?)d.Amount) ?? 0m;
                var activeCampaigns = await _unitOfWork.Repository<Campaign, int>().GetTable().CountAsync(c => c.Status == "Active");
                var userDonations = await _unitOfWork.Repository<Donation, int>().GetTable().Where(d => d.DonorId == userId && d.Status == "Success").SumAsync(d => (decimal?)d.Amount) ?? 0m;
                var volunteeringApps = await _unitOfWork.Repository<VolunteeringApplication, int>().GetTable().CountAsync(a => a.VolunteerId == userId && a.Status == "Accepted");

                return $"- الحملات النشطة: {activeCampaigns}\n- تبرعات المنصة: {totalDonations:N0} جنيه\n- تبرعاتك: {userDonations:N0} جنيه\n- فرص التطوع المقبولة: {volunteeringApps}";
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Could not build platform context.");
                return "إحصائيات المنصة غير متاحة.";
            }
        }

        private async Task<string> CallGeminiJsonAsync(string prompt, string systemInstruction, int maxTokens = 2000)
        {
            var url = $"{GeminiBaseUrl}/{GeminiModel}:generateContent?key={_apiKey}";
            var requestBody = new
            {
                system_instruction = new { parts = new[] { new { text = systemInstruction } } },
                contents = new[] { new { parts = new[] { new { text = prompt } } } },
                generationConfig = new { response_mime_type = "application/json", temperature = 0.4, max_output_tokens = maxTokens }
            };
            return await SendGeminiRequestAsync(url, requestBody);
        }

        private async Task<string> CallGeminiChatAsync(List<object> contents, string systemInstruction, int maxTokens = 1500)
        {
            var url = $"{GeminiBaseUrl}/{GeminiModel}:generateContent?key={_apiKey}";
            var requestBody = new
            {
                system_instruction = new { parts = new[] { new { text = systemInstruction } } },
                contents = contents,
                generationConfig = new { temperature = 0.7, max_output_tokens = maxTokens }
            };
            return await SendGeminiRequestAsync(url, requestBody);
        }

        private async Task<string> SendGeminiRequestAsync(string url, object requestBody)
        {
            var json = JsonSerializer.Serialize(requestBody, new JsonSerializerOptions { DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull });
            using var httpRequest = new System.Net.Http.HttpRequestMessage(System.Net.Http.HttpMethod.Post, url)
            {
                Content = new StringContent(json, Encoding.UTF8, "application/json")
            };

            var response = await _httpClient.SendAsync(httpRequest);

            if (!response.IsSuccessStatusCode)
            {
                var errorBody = await response.Content.ReadAsStringAsync();
                _logger.LogError("Gemini API call failed. Status: {Status}. Error: {Error}", (int)response.StatusCode, errorBody);
                throw new Exception($"Gemini API error: {(int)response.StatusCode}");
            }

            var responseBody = await response.Content.ReadAsStringAsync();
            using var doc = JsonDocument.Parse(responseBody);
            var text = doc.RootElement.GetProperty("candidates")[0].GetProperty("content").GetProperty("parts")[0].GetProperty("text").GetString();

            return text ?? string.Empty;
        }

        private static T? SafeDeserialize<T>(string raw)
        {
            if (string.IsNullOrWhiteSpace(raw)) return default;

            var cleaned = raw.Trim();
            if (cleaned.StartsWith("```"))
            {
                var firstNewline = cleaned.IndexOf('\n');
                var lastFence = cleaned.LastIndexOf("```");

                if (firstNewline >= 0 && lastFence > firstNewline)
                {
                    cleaned = cleaned.Substring(firstNewline + 1, lastFence - firstNewline - 1).Trim();
                }
            }

            try
            {
                return JsonSerializer.Deserialize<T>(cleaned, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true,
                    AllowTrailingCommas = true
                });
            }
            catch
            {
                return default;
            }
        }
        // ==========================================
        // Helper: AI Moderation (Needed by CommunityService)
        // ==========================================
        public async Task<AIModerationResponseDto> ModerateContentAsync(string content)
        {
            var systemPrompt = "أنت مشرف محتوى ذكي في منصة خيرية. مهمتك هي مراجعة المنشورات للتأكد من خلوها من الألفاظ النابية، التحريض، أو المحتوى غير اللائق. أجب بـ JSON فقط.";
            var userPrompt = $"حلل المحتوى التالي:\n'{content}'\n\nأرجع JSON بهذا الشكل:\n{{\"IsApproved\": true/false, \"Reason\": \"سبب القبول أو الرفض\", \"FlaggedKeywords\": [\"كلمة1\"]}}";

            try
            {
                var rawResult = await CallGeminiJsonAsync(userPrompt, systemPrompt);
                return SafeDeserialize<AIModerationResponseDto>(rawResult) ?? new AIModerationResponseDto { IsApproved = true };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "AI Moderation failed.");
                return new AIModerationResponseDto { IsApproved = true };
            }
        }
    }
}