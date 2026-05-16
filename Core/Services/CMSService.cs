using AutoMapper;
using Domain.Entities;
using Domain.Repositories;
using Microsoft.EntityFrameworkCore;
using Service.Abstraction;
using Shared.DTOs.CMS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Services
{
    public class CMSService : ICMSService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public CMSService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<IEnumerable<CMSPageDto>> GetAllPagesAsync()
        {
            var pages = await _unitOfWork.Repository<CMSPage, int>().GetTable().ToListAsync();
            return _mapper.Map<IEnumerable<CMSPageDto>>(pages);
        }

        public async Task<CMSPageDto?> GetPageBySlugAsync(string slug)
        {
            var page = await _unitOfWork.Repository<CMSPage, int>().GetTable()
                .FirstOrDefaultAsync(p => p.Slug == slug && p.IsActive);
            return _mapper.Map<CMSPageDto>(page);
        }

        public async Task<bool> UpsertPageAsync(CMSPageDto pageDto)
        {
            var page = _mapper.Map<CMSPage>(pageDto);
            page.LastUpdated = DateTime.UtcNow;

            if (page.Id > 0)
                _unitOfWork.Repository<CMSPage, int>().Update(page);
            else
                await _unitOfWork.Repository<CMSPage, int>().AddAsync(page);

            await _unitOfWork.CompleteAsync();
            return true;
        }

        public async Task<bool> DeletePageAsync(int id)
        {
            var page = await _unitOfWork.Repository<CMSPage, int>().GetByIdAsync(id);
            if (page != null)
            {
                _unitOfWork.Repository<CMSPage, int>().Delete(page);
                await _unitOfWork.CompleteAsync();
            }
            return true;
        }

        public async Task<IEnumerable<SliderDto>> GetSlidersAsync(bool activeOnly = true)
        {
            var query = _unitOfWork.Repository<Slider, int>().GetTable();
            if (activeOnly)
                query = query.Where(s => s.IsActive && (s.ExpiryDate == null || s.ExpiryDate > DateTime.UtcNow));
            
            var sliders = await query.OrderBy(s => s.Order).ToListAsync();
            return _mapper.Map<IEnumerable<SliderDto>>(sliders);
        }

        public async Task<bool> AddSliderAsync(SliderDto sliderDto)
        {
            var slider = _mapper.Map<Slider>(sliderDto);
            await _unitOfWork.Repository<Slider, int>().AddAsync(slider);
            await _unitOfWork.CompleteAsync();
            return true;
        }

        public async Task<bool> UpdateSliderAsync(SliderDto sliderDto)
        {
            var slider = _mapper.Map<Slider>(sliderDto);
            _unitOfWork.Repository<Slider, int>().Update(slider);
            await _unitOfWork.CompleteAsync();
            return true;
        }

        public async Task<bool> DeleteSliderAsync(int id)
        {
            var slider = await _unitOfWork.Repository<Slider, int>().GetByIdAsync(id);
            if (slider != null)
            {
                _unitOfWork.Repository<Slider, int>().Delete(slider);
                await _unitOfWork.CompleteAsync();
            }
            return true;
        }

        public async Task<bool> ReorderSlidersAsync(IEnumerable<int> orderedIds)
        {
            int order = 1;
            foreach (var id in orderedIds)
            {
                var slider = await _unitOfWork.Repository<Slider, int>().GetByIdAsync(id);
                if (slider != null)
                {
                    slider.Order = order++;
                    _unitOfWork.Repository<Slider, int>().Update(slider);
                }
            }
            await _unitOfWork.CompleteAsync();
            return true;
        }

        public async Task<IEnumerable<BannerDto>> GetBannersAsync()
        {
            var banners = await _unitOfWork.Repository<Banner, int>().GetTable().ToListAsync();
            return _mapper.Map<IEnumerable<BannerDto>>(banners);
        }

        public async Task<bool> UpsertBannerAsync(BannerDto bannerDto)
        {
            var banner = _mapper.Map<Banner>(bannerDto);
            if (banner.Id > 0)
                _unitOfWork.Repository<Banner, int>().Update(banner);
            else
                await _unitOfWork.Repository<Banner, int>().AddAsync(banner);

            await _unitOfWork.CompleteAsync();
            return true;
        }

        public async Task<IEnumerable<AdDto>> GetAdsAsync()
        {
            var ads = await _unitOfWork.Repository<Advertisement, int>().GetTable().ToListAsync();
            return _mapper.Map<IEnumerable<AdDto>>(ads);
        }

        public async Task<bool> UpsertAdAsync(AdDto adDto)
        {
            var ad = _mapper.Map<Advertisement>(adDto);
            if (ad.Id > 0)
                _unitOfWork.Repository<Advertisement, int>().Update(ad);
            else
                await _unitOfWork.Repository<Advertisement, int>().AddAsync(ad);

            await _unitOfWork.CompleteAsync();
            return true;
        }

        public async Task<HomeContentDto> GetHomeContentAsync()
        {
            // Placeholder for home content aggregation
            return new HomeContentDto
            {
                Sliders = await GetSlidersAsync(),
                ActiveBanners = (await GetBannersAsync()).Where(b => b.IsActive)
            };
        }

        public async Task<bool> UpdateHomeSectionAsync(string sectionName, string content)
        {
            // Update a setting that holds the home section content
            var setting = await _unitOfWork.Repository<SystemSetting, int>().GetTable()
                .FirstOrDefaultAsync(s => s.Key == $"HomeSection_{sectionName}");
            
            if (setting == null)
            {
                await _unitOfWork.Repository<SystemSetting, int>().AddAsync(new SystemSetting 
                { 
                    Key = $"HomeSection_{sectionName}", 
                    Value = content,
                    Group = "Home"
                });
            }
            else
            {
                setting.Value = content;
                _unitOfWork.Repository<SystemSetting, int>().Update(setting);
            }

            await _unitOfWork.CompleteAsync();
            return true;
        }
    }
}
