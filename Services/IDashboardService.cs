using AssetManagement.Models;

namespace AssetManagement.Services
{
    public interface IDashboardService
    {
        Task<DashboardData> GetDashboardDataAsync();
        Task<List<Asset>> GetRecentAssetsAsync(int count = 5);
        Task<List<Asset>> GetAssetsNearingWarrantyExpiryAsync(int days = 30);
    }
}