using Microsoft.EntityFrameworkCore;
using AssetManagement.Data;
using AssetManagement.Models;

namespace AssetManagement.Services
{
    public class AssetService : IAssetService
    {
        private readonly ApplicationDbContext _context;

        public AssetService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Asset>> GetAllAssetsAsync()
        {
            return await _context.Assets
                .OrderBy(a => a.AssetName)
                .ToListAsync();
        }

        public async Task<Asset?> GetAssetByIdAsync(int id)
        {
            return await _context.Assets
                .Include(a => a.AssetAssignments)
                .ThenInclude(aa => aa.Employee)
                .FirstOrDefaultAsync(a => a.Id == id);
        }

        public async Task<Asset> CreateAssetAsync(Asset asset)
        {
            asset.CreatedDate = DateTime.Now;
            asset.UpdatedDate = DateTime.Now;
            _context.Assets.Add(asset);
            await _context.SaveChangesAsync();
            return asset;
        }

        public async Task<Asset> UpdateAssetAsync(Asset asset)
        {
            asset.UpdatedDate = DateTime.Now;
            _context.Entry(asset).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return asset;
        }

        public async Task<bool> DeleteAssetAsync(int id)
        {
            var asset = await _context.Assets
                .Include(a => a.AssetAssignments)
                .FirstOrDefaultAsync(a => a.Id == id);

            if (asset == null)
                return false;

            // Check if asset has active assignments
            if (asset.AssetAssignments.Any(aa => aa.IsActive))
                throw new InvalidOperationException("Cannot delete asset with active assignments.");

            _context.Assets.Remove(asset);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> AssetExistsAsync(int id)
        {
            return await _context.Assets.AnyAsync(a => a.Id == id);
        }

        public async Task<PagedResult<Asset>> GetAssetsPagedAsync(AssetSearchFilter filter)
        {
            var query = _context.Assets
                .Include(a => a.AssetAssignments.Where(aa => aa.IsActive))
                .ThenInclude(aa => aa.Employee)
                .AsQueryable();

            // Apply filters
            if (!string.IsNullOrEmpty(filter.AssetType))
                query = query.Where(a => a.AssetType.Contains(filter.AssetType));

            if (filter.Status.HasValue)
                query = query.Where(a => a.Status == filter.Status.Value);

            if (!string.IsNullOrEmpty(filter.SerialNumber))
                query = query.Where(a => a.SerialNumber.Contains(filter.SerialNumber));

            if (!string.IsNullOrEmpty(filter.AssignedEmployee))
                query = query.Where(a => a.AssetAssignments.Any(aa => aa.IsActive && 
                    aa.Employee.FullName.Contains(filter.AssignedEmployee)));

            if (!string.IsNullOrEmpty(filter.SearchTerm))
            {
                query = query.Where(a => a.AssetName.Contains(filter.SearchTerm) ||
                                       a.MakeModel.Contains(filter.SearchTerm) ||
                                       a.SerialNumber.Contains(filter.SearchTerm));
            }

            // Apply sorting
            query = filter.SortBy.ToLower() switch
            {
                "assettype" => filter.SortDescending ? query.OrderByDescending(a => a.AssetType) : query.OrderBy(a => a.AssetType),
                "status" => filter.SortDescending ? query.OrderByDescending(a => a.Status) : query.OrderBy(a => a.Status),
                "purchasedate" => filter.SortDescending ? query.OrderByDescending(a => a.PurchaseDate) : query.OrderBy(a => a.PurchaseDate),
                _ => filter.SortDescending ? query.OrderByDescending(a => a.AssetName) : query.OrderBy(a => a.AssetName)
            };

            var totalCount = await query.CountAsync();
            var items = await query
                .Skip((filter.PageNumber - 1) * filter.PageSize)
                .Take(filter.PageSize)
                .ToListAsync();

            return new PagedResult<Asset>
            {
                Items = items,
                TotalCount = totalCount,
                PageNumber = filter.PageNumber,
                PageSize = filter.PageSize
            };
        }

        public async Task<List<Asset>> GetAvailableAssetsAsync()
        {
            return await _context.Assets
                .Where(a => a.Status == AssetStatus.Available)
                .OrderBy(a => a.AssetName)
                .ToListAsync();
        }

        public async Task<List<string>> GetAssetTypesAsync()
        {
            return await _context.Assets
                .Select(a => a.AssetType)
                .Distinct()
                .OrderBy(t => t)
                .ToListAsync();
        }

        public async Task<bool> AssignAssetAsync(int assetId, int employeeId, string notes)
        {
            var asset = await _context.Assets.FindAsync(assetId);
            if (asset == null || asset.Status != AssetStatus.Available)
                return false;

            var employee = await _context.Employees.FindAsync(employeeId);
            if (employee == null || employee.Status != EmployeeStatus.Active)
                return false;

            // Create assignment
            var assignment = new AssetAssignment
            {
                AssetId = assetId,
                EmployeeId = employeeId,
                AssignedDate = DateTime.Now,
                Notes = notes,
                IsActive = true,
                CreatedDate = DateTime.Now
            };

            _context.AssetAssignments.Add(assignment);

            // Update asset status
            asset.Status = AssetStatus.Assigned;
            asset.UpdatedDate = DateTime.Now;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ReturnAssetAsync(int assetId, string notes)
        {
            var assignment = await _context.AssetAssignments
                .Where(aa => aa.AssetId == assetId && aa.IsActive)
                .FirstOrDefaultAsync();

            if (assignment == null)
                return false;

            var asset = await _context.Assets.FindAsync(assetId);
            if (asset == null)
                return false;

            // Update assignment
            assignment.ReturnedDate = DateTime.Now;
            assignment.IsActive = false;
            if (!string.IsNullOrEmpty(notes))
                assignment.Notes += $" | Return notes: {notes}";

            // Update asset status
            asset.Status = AssetStatus.Available;
            asset.UpdatedDate = DateTime.Now;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> AssignAssetAsync(AssetAssignment assignment)
        {
            var asset = await _context.Assets.FindAsync(assignment.AssetId);
            if (asset == null || asset.Status != AssetStatus.Available)
                return false;

            var employee = await _context.Employees.FindAsync(assignment.EmployeeId);
            if (employee == null || employee.Status != EmployeeStatus.Active)
                return false;

            // Set assignment properties
            assignment.CreatedDate = DateTime.Now;
            assignment.IsActive = true;

            _context.AssetAssignments.Add(assignment);

            // Update asset status
            asset.Status = AssetStatus.Assigned;
            asset.UpdatedDate = DateTime.Now;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ReturnAssetAsync(int assignmentId, DateTime returnDate, AssetCondition condition, string notes)
        {
            var assignment = await _context.AssetAssignments
                .Include(aa => aa.Asset)
                .FirstOrDefaultAsync(aa => aa.Id == assignmentId);

            if (assignment == null || !assignment.IsActive)
                return false;

            // Update assignment
            assignment.ReturnedDate = returnDate;
            assignment.IsActive = false;
            if (!string.IsNullOrEmpty(notes))
                assignment.Notes += $" | Return notes: {notes}";

            // Update asset status and condition
            assignment.Asset.Status = AssetStatus.Available;
            assignment.Asset.Condition = condition;
            assignment.Asset.UpdatedDate = DateTime.Now;

            await _context.SaveChangesAsync();
            return true;
        }
    }
}