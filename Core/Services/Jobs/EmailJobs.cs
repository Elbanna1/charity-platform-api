using Service.Abstraction;
using System.Threading.Tasks;
using Hangfire;

namespace Services.Jobs
{
    public class EmailJobs
    {
        private readonly IEmailService _emailService;

        public EmailJobs(IEmailService emailService)
        {
            _emailService = emailService;
        }

        [Queue("critical")]
        [AutomaticRetry(Attempts = 5)]
        public async Task SendOtpEmailAsync(string email, string otp)
        {
            var subject = "كود التحقق الخاص بك - منصة العطاء";
            var body = $@"
                <div style='font-family: ""Segoe UI"", Tahoma, Geneva, Verdana, sans-serif; max-width: 600px; margin: 0 auto; border: 1px solid #e0e0e0; border-radius: 12px; overflow: hidden; box-shadow: 0 4px 15px rgba(0,0,0,0.05);'>
                    <div style='background: linear-gradient(135deg, #1a73e8 0%, #0d47a1 100%); padding: 30px; text-align: center; color: white;'>
                        <h1 style='margin: 0; font-size: 24px; letter-spacing: 1px;'>منصة العطاء</h1>
                        <p style='margin-top: 10px; opacity: 0.9;'>نظام التطوع والجمعيات الخيرية</p>
                    </div>
                    <div style='padding: 40px; background-color: #ffffff; text-align: right;' dir='rtl'>
                        <h2 style='color: #202124; margin-bottom: 20px;'>مرحباً بك،</h2>
                        <p style='color: #5f6368; line-height: 1.6; font-size: 16px;'>
                            لقد تلقينا طلباً للتحقق من حسابك. يرجى استخدام رمز التحقق (OTP) التالي لإكمال العملية:
                        </p>
                        <div style='background-color: #f8f9fa; padding: 25px; border-radius: 10px; text-align: center; margin: 30px 0; border: 2px dashed #1a73e8;'>
                            <span style='font-size: 42px; font-weight: bold; color: #1a73e8; letter-spacing: 8px;'>{otp}</span>
                        </div>
                        <p style='color: #d93025; font-size: 14px;'>هذا الرمز صالح لمدة 15 دقيقة فقط. يرجى عدم مشاركته مع أي شخص.</p>
                        <hr style='border: none; border-top: 1px solid #eee; margin: 30px 0;'>
                        <p style='color: #9aa0a6; font-size: 12px; text-align: center;'>
                            إذا لم تقم بطلب هذا الرمز، يمكنك تجاهل هذا البريد الإلكتروني بأمان.
                        </p>
                    </div>
                    <div style='background-color: #f8f9fa; padding: 20px; text-align: center; border-top: 1px solid #eee;'>
                        <p style='margin: 0; color: #70757a; font-size: 12px;'>&copy; {DateTime.Now.Year} منصة العطاء. جميع الحقوق محفوظة.</p>
                    </div>
                </div>";

            await _emailService.SendEmailAsync(email, subject, body);
        }

        [Queue("default")]
        public async Task SendWelcomeEmailAsync(string email, string userName)
        {
            await _emailService.SendEmailAsync(email, "مرحباً بك في منصة العطاء", $"مرحباً {userName}، شكراً لانضمامك إلينا.");
        }

        [Queue("critical")]
        public async Task SendResetPasswordEmailAsync(string email, string name, string otp)
        {
            var subject = "إعادة تعيين كلمة المرور - منصة العطاء";
            var body = $@"
                <div style='font-family: ""Segoe UI"", Tahoma, Geneva, Verdana, sans-serif; max-width: 600px; margin: 0 auto; border: 1px solid #e0e0e0; border-radius: 12px; overflow: hidden; box-shadow: 0 4px 15px rgba(0,0,0,0.05);'>
                    <div style='background: linear-gradient(135deg, #f44336 0%, #d32f2f 100%); padding: 30px; text-align: center; color: white;'>
                        <h1 style='margin: 0; font-size: 24px; letter-spacing: 1px;'>منصة العطاء</h1>
                        <p style='margin-top: 10px; opacity: 0.9;'>إعادة تعيين كلمة المرور</p>
                    </div>
                    <div style='padding: 40px; background-color: #ffffff; text-align: right;' dir='rtl'>
                        <h2 style='color: #202124; margin-bottom: 20px;'>مرحباً {name}،</h2>
                        <p style='color: #5f6368; line-height: 1.6; font-size: 16px;'>
                            لقد تلقينا طلباً لإعادة تعيين كلمة المرور الخاصة بك. يرجى استخدام رمز التحقق التالي لإكمال العملية:
                        </p>
                        <div style='background-color: #f8f9fa; padding: 25px; border-radius: 10px; text-align: center; margin: 30px 0; border: 2px dashed #d32f2f;'>
                            <span style='font-size: 42px; font-weight: bold; color: #d32f2f; letter-spacing: 8px;'>{otp}</span>
                        </div>
                        <p style='color: #d93025; font-size: 14px;'>هذا الرمز صالح لمدة 15 دقيقة فقط. يرجى عدم مشاركته مع أي شخص.</p>
                        <p style='color: #5f6368; font-size: 14px;'>إذا لم تطلب هذا التغيير، يمكنك تجاهل هذا البريد الإلكتروني.</p>
                        <hr style='border: none; border-top: 1px solid #eee; margin: 30px 0;'>
                    </div>
                    <div style='background-color: #f8f9fa; padding: 20px; text-align: center; border-top: 1px solid #eee;'>
                        <p style='margin: 0; color: #70757a; font-size: 12px;'>&copy; {DateTime.Now.Year} منصة العطاء. جميع الحقوق محفوظة.</p>
                    </div>
                </div>";

            await _emailService.SendEmailAsync(email, subject, body);
        }
    }
}
