using AutoMapper;
using Domain.Entities;
using Domain.Exceptions;
using Domain.Repositories;
using Microsoft.EntityFrameworkCore;
using Service.Abstraction;
using Shared.DTOs.Donation;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Services
{
    public class DonationService : IDonationService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        private readonly IRealTimeService _realTimeService;
        private readonly IGamificationService _gamificationService;

        public DonationService(IUnitOfWork unitOfWork, IMapper mapper, IRealTimeService realTimeService, IGamificationService gamificationService)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _realTimeService = realTimeService;
            _gamificationService = gamificationService;
        }

        public async Task<DonationResponseDto> CreateDonationAsync(string donorId, CreateDonationDto request)
        {
            var campaign = await _unitOfWork.Repository<Campaign, int>().GetByIdAsync(request.CampaignId);

            if (campaign == null)
                throw new NotFoundException("الحملة غير موجودة.");

            if (campaign.Status != "Active")
                throw new BadRequestException("لا يمكن التبرع، هذه الحملة مغلقة أو مكتملة.");

            var donation = _mapper.Map<Donation>(request);
            donation.DonorId = donorId;
            donation.Status = "Pending"; // Always start as pending

            await _unitOfWork.Repository<Donation, int>().AddAsync(donation);
            await _unitOfWork.CompleteAsync();

            var donationResponse = _mapper.Map<DonationResponseDto>(donation);

            return donationResponse;
        }

        public async Task<IEnumerable<DonationResponseDto>> GetDonorHistoryAsync(string donorId)
        {
            var donations = await _unitOfWork.Repository<Donation, int>().GetTable()
                .Include(d => d.Campaign)
                .Include(d => d.Donor)
                .Where(d => d.DonorId == donorId)
                .OrderByDescending(d => d.DonationDate)
                .ToListAsync();

            return _mapper.Map<IEnumerable<DonationResponseDto>>(donations);
        }

        public async Task<IEnumerable<DonationResponseDto>> GetCampaignDonationsAsync(int campaignId)
        {
            var campaignExists = await _unitOfWork.Repository<Campaign, int>().GetTable().AnyAsync(c => c.Id == campaignId);

            if (!campaignExists)
                throw new NotFoundException("الحملة غير موجودة.");

            var donations = await _unitOfWork.Repository<Donation, int>().GetTable()
                .Include(d => d.Campaign)
                .Include(d => d.Donor)
                .Where(d => d.CampaignId == campaignId)
                .OrderByDescending(d => d.DonationDate)
                .ToListAsync();

            return _mapper.Map<IEnumerable<DonationResponseDto>>(donations);
        }
    }
}