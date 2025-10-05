using AssetManagement.Models;

namespace AssetManagement.Services
{
    public interface IReportService
    {
        Task<List<AssetAssignment>> GetAssetAssignmentHistoryAsync(int? assetId = null, int? employeeId = null);
        Task<List<Asset>> GetAssetsNearingWarrantyExpiryAsync(int daysThreshold = 30);
        Task<byte[]> ExportAssetsToExcelAsync(AssetSearchFilter? filter = null);
        Task<byte[]> ExportAssetAssignmentsToExcelAsync();
    }
}