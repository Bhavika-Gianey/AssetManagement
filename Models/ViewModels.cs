namespace AssetManagement.Models
{
    public class DashboardData
    {
        public int TotalAssets { get; set; }
        public int AvailableAssets { get; set; }
        public int AssignedAssets { get; set; }
        public int SpareAssets { get; set; }
        public int UnderRepairAssets { get; set; }
        public int RetiredAssets { get; set; }
        public int TotalEmployees { get; set; }
        public int ActiveAssignments { get; set; }
        public List<Asset> RecentAssets { get; set; } = new();
        public List<Asset> ExpiringWarrantyAssets { get; set; } = new();
    }

    public class AssetSearchFilter
    {
        public string? AssetType { get; set; }
        public AssetStatus? Status { get; set; }
        public string? SerialNumber { get; set; }
        public string? AssignedEmployee { get; set; }
        public string? SearchTerm { get; set; }
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public string SortBy { get; set; } = "AssetName";
        public bool SortDescending { get; set; } = false;
    }

    public class PagedResult<T>
    {
        public List<T> Items { get; set; } = new();
        public int TotalCount { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public int TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize);
        public bool HasPreviousPage => PageNumber > 1;
        public bool HasNextPage => PageNumber < TotalPages;
    }


}