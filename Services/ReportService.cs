using Microsoft.EntityFrameworkCore;
using Dapper;
using System.Data;
using Microsoft.Data.SqlClient;
using ClosedXML.Excel;
using AssetManagement.Data;
using AssetManagement.Models;

namespace AssetManagement.Services
{
    public class ReportService : IReportService
    {
        private readonly ApplicationDbContext _context;
        private readonly IConfiguration _configuration;

        public ReportService(ApplicationDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        public async Task<List<AssetAssignment>> GetAssetAssignmentHistoryAsync(int? assetId = null, int? employeeId = null)
        {
            var query = _context.AssetAssignments
                .Include(aa => aa.Asset)
                .Include(aa => aa.Employee)
                .AsQueryable();

            if (assetId.HasValue)
                query = query.Where(aa => aa.AssetId == assetId.Value);

            if (employeeId.HasValue)
                query = query.Where(aa => aa.EmployeeId == employeeId.Value);

            return await query
                .OrderByDescending(aa => aa.AssignedDate)
                .ToListAsync();
        }

        public async Task<List<Asset>> GetAssetsNearingWarrantyExpiryAsync(int daysThreshold = 30)
        {
            var thresholdDate = DateTime.Now.AddDays(daysThreshold);
            
            return await _context.Assets
                .Where(a => a.WarrantyExpiryDate.HasValue 
                         && a.WarrantyExpiryDate <= thresholdDate 
                         && a.Status != AssetStatus.Retired)
                .OrderBy(a => a.WarrantyExpiryDate)
                .ToListAsync();
        }

        public async Task<byte[]> ExportAssetsToExcelAsync(AssetSearchFilter? filter = null)
        {
            var assets = await _context.Assets.ToListAsync();

            using var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add("Assets");

            // Headers
            worksheet.Cell(1, 1).Value = "Asset Name";
            worksheet.Cell(1, 2).Value = "Asset Type";
            worksheet.Cell(1, 3).Value = "Make/Model";
            worksheet.Cell(1, 4).Value = "Serial Number";
            worksheet.Cell(1, 5).Value = "Status";
            worksheet.Cell(1, 6).Value = "Condition";
            worksheet.Cell(1, 7).Value = "Purchase Date";
            worksheet.Cell(1, 8).Value = "Warranty Expiry";
            worksheet.Cell(1, 9).Value = "Is Spare";

            // Data
            for (int i = 0; i < assets.Count; i++)
            {
                var asset = assets[i];
                var row = i + 2;

                worksheet.Cell(row, 1).Value = asset.AssetName;
                worksheet.Cell(row, 2).Value = asset.AssetType.ToString();
                worksheet.Cell(row, 3).Value = asset.MakeModel;
                worksheet.Cell(row, 4).Value = asset.SerialNumber;
                worksheet.Cell(row, 5).Value = asset.Status.ToString();
                worksheet.Cell(row, 6).Value = asset.Condition.ToString();
                worksheet.Cell(row, 7).Value = asset.PurchaseDate?.ToString("yyyy-MM-dd") ?? "";
                worksheet.Cell(row, 8).Value = asset.WarrantyExpiryDate?.ToString("yyyy-MM-dd") ?? "";
                worksheet.Cell(row, 9).Value = asset.IsSpare ? "Yes" : "No";
            }

            // Auto-fit columns
            worksheet.Columns().AdjustToContents();

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            return stream.ToArray();
        }

        public async Task<byte[]> ExportAssetAssignmentsToExcelAsync()
        {
            var assignments = await _context.AssetAssignments
                .Include(aa => aa.Asset)
                .Include(aa => aa.Employee)
                .OrderByDescending(aa => aa.AssignedDate)
                .ToListAsync();

            using var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add("Asset Assignments");

            // Headers
            worksheet.Cell(1, 1).Value = "Asset Name";
            worksheet.Cell(1, 2).Value = "Serial Number";
            worksheet.Cell(1, 3).Value = "Employee Name";
            worksheet.Cell(1, 4).Value = "Department";
            worksheet.Cell(1, 5).Value = "Assigned Date";
            worksheet.Cell(1, 6).Value = "Returned Date";
            worksheet.Cell(1, 7).Value = "Status";
            worksheet.Cell(1, 8).Value = "Notes";

            // Data
            for (int i = 0; i < assignments.Count; i++)
            {
                var assignment = assignments[i];
                var row = i + 2;

                worksheet.Cell(row, 1).Value = assignment.Asset?.AssetName ?? "";
                worksheet.Cell(row, 2).Value = assignment.Asset?.SerialNumber ?? "";
                worksheet.Cell(row, 3).Value = assignment.Employee?.FullName ?? "";
                worksheet.Cell(row, 4).Value = assignment.Employee?.Department ?? "";
                worksheet.Cell(row, 5).Value = assignment.AssignedDate.ToString("yyyy-MM-dd HH:mm");
                worksheet.Cell(row, 6).Value = assignment.ReturnedDate?.ToString("yyyy-MM-dd HH:mm") ?? "";
                worksheet.Cell(row, 7).Value = assignment.IsActive ? "Active" : "Returned";
                worksheet.Cell(row, 8).Value = assignment.Notes ?? "";
            }

            // Auto-fit columns
            worksheet.Columns().AdjustToContents();

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            return stream.ToArray();
        }
    }
}