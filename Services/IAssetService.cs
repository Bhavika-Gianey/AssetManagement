using AssetManagement.Models;

namespace AssetManagement.Services
{
    public interface IAssetService
    {
        Task<List<Asset>> GetAllAssetsAsync();
        Task<Asset?> GetAssetByIdAsync(int id);
        Task<Asset> CreateAssetAsync(Asset asset);
        Task<Asset> UpdateAssetAsync(Asset asset);
        Task<bool> DeleteAssetAsync(int id);
        Task<bool> AssetExistsAsync(int id);
        Task<PagedResult<Asset>> GetAssetsPagedAsync(AssetSearchFilter filter);
        Task<List<Asset>> GetAvailableAssetsAsync();
        Task<List<string>> GetAssetTypesAsync();
        Task<bool> AssignAssetAsync(int assetId, int employeeId, string notes);
        Task<bool> AssignAssetAsync(AssetAssignment assignment);
        Task<bool> ReturnAssetAsync(int assetId, string notes);
        Task<bool> ReturnAssetAsync(int assignmentId, DateTime returnDate, AssetCondition condition, string notes);
    }
}