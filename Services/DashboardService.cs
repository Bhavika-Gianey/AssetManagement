using Microsoft.EntityFrameworkCore;
using AssetManagement.Data;
using AssetManagement.Models;

namespace AssetManagement.Services
{
    public class DashboardService : IDashboardService
    {
        private readonly ApplicationDbContext _context;

        public DashboardService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<DashboardData> GetDashboardDataAsync()
        {
            var dashboardData = new DashboardData();

            try
            {
                // Get asset counts by status
                var assetCounts = await _context.Assets
                    .GroupBy(a => a.Status)
                    .Select(g => new { Status = g.Key, Count = g.Count() })
                    .ToListAsync();

                dashboardData.TotalAssets = assetCounts.Sum(a => a.Count);
                dashboardData.AvailableAssets = assetCounts.FirstOrDefault(a => a.Status == AssetStatus.Available)?.Count ?? 0;
                dashboardData.AssignedAssets = assetCounts.FirstOrDefault(a => a.Status == AssetStatus.Assigned)?.Count ?? 0;
                dashboardData.UnderRepairAssets = assetCounts.FirstOrDefault(a => a.Status == AssetStatus.UnderRepair)?.Count ?? 0;
                dashboardData.RetiredAssets = assetCounts.FirstOrDefault(a => a.Status == AssetStatus.Retired)?.Count ?? 0;

                // Get spare assets count
                dashboardData.SpareAssets = await _context.Assets
                    .CountAsync(a => a.IsSpare && a.Status == AssetStatus.Available);

                // Get employee count
                dashboardData.TotalEmployees = await _context.Employees
                    .CountAsync(e => e.Status == EmployeeStatus.Active);

                // Get active assignments count
                dashboardData.ActiveAssignments = await _context.AssetAssignments
                    .CountAsync(aa => aa.IsActive);

                // Get recent assets (last 5 added)
                dashboardData.RecentAssets = await GetRecentAssetsAsync(5);

                // Get assets with expiring warranties
                dashboardData.ExpiringWarrantyAssets = await GetAssetsNearingWarrantyExpiryAsync(30);
            }
            catch (Exception ex)
            {
                // Log error (implement logging as needed)
                Console.WriteLine($"Error loading dashboard data: {ex.Message}");
            }

            return dashboardData;
        }

        public async Task<List<Asset>> GetRecentAssetsAsync(int count = 5)
        {
            try
            {
                return await _context.Assets
                    .OrderByDescending(a => a.CreatedDate)
                    .Take(count)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading recent assets: {ex.Message}");
                return new List<Asset>();
            }
        }

        public async Task<List<Asset>> GetAssetsNearingWarrantyExpiryAsync(int days = 30)
        {
            try
            {
                var thresholdDate = DateTime.Now.AddDays(days);
                
                return await _context.Assets
                    .Where(a => a.WarrantyExpiryDate != null 
                             && a.WarrantyExpiryDate <= thresholdDate 
                             && a.Status != AssetStatus.Retired)
                    .OrderBy(a => a.WarrantyExpiryDate)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading assets with expiring warranties: {ex.Message}");
                return new List<Asset>();
            }
        }
    }
}