using Shared.DTOs.CMS;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Service.Abstraction
{
    public interface ICMSService
    {
        // Pages
        Task<IEnumerable<CMSPageDto>> GetAllPagesAsync();
        Task<CMSPageDto?> GetPageBySlugAsync(string slug);
        Task<bool> UpsertPageAsync(CMSPageDto page);
        Task<bool> DeletePageAsync(int id);

        // Sliders
        Task<IEnumerable<SliderDto>> GetSlidersAsync(bool activeOnly = true);
        Task<bool> AddSliderAsync(SliderDto slider);
        Task<bool> UpdateSliderAsync(SliderDto slider);
        Task<bool> DeleteSliderAsync(int id);
        Task<bool> ReorderSlidersAsync(IEnumerable<int> orderedIds);

        // Banners & Ads
        Task<IEnumerable<BannerDto>> GetBannersAsync();
        Task<bool> UpsertBannerAsync(BannerDto banner);
        Task<IEnumerable<AdDto>> GetAdsAsync();
        Task<bool> UpsertAdAsync(AdDto ad);

        // Home Sections
        Task<HomeContentDto> GetHomeContentAsync();
        Task<bool> UpdateHomeSectionAsync(string sectionName, string content);
    }
}
