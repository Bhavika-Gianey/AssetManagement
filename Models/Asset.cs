using System.ComponentModel.DataAnnotations;

namespace AssetManagement.Models
{
    public class Asset
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Asset Name")]
        [StringLength(100)]
        public string AssetName { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Asset Type")]
        [StringLength(50)]
        public string AssetType { get; set; } = string.Empty;

        [Display(Name = "Make/Model")]
        [StringLength(100)]
        public string MakeModel { get; set; } = string.Empty;

        [Display(Name = "Serial Number")]
        [StringLength(100)]
        public string SerialNumber { get; set; } = string.Empty;

        [Display(Name = "Purchase Date")]
        [DataType(DataType.Date)]
        public DateTime? PurchaseDate { get; set; }

        [Display(Name = "Warranty Expiry Date")]
        [DataType(DataType.Date)]
        public DateTime? WarrantyExpiryDate { get; set; }

        public AssetCondition Condition { get; set; } = AssetCondition.New;

        public AssetStatus Status { get; set; } = AssetStatus.Available;

        [Display(Name = "Is Spare")]
        public bool IsSpare { get; set; } = false;

        [Display(Name = "Specifications/Details")]
        [StringLength(500)]
        public string Specifications { get; set; } = string.Empty;

        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public DateTime UpdatedDate { get; set; } = DateTime.Now;

        // Navigation properties
        public virtual ICollection<AssetAssignment> AssetAssignments { get; set; } = new List<AssetAssignment>();
    }

    public enum AssetCondition
    {
        New = 1,
        Good = 2,
        NeedsRepair = 3,
        Damaged = 4
    }

    public enum AssetStatus
    {
        Available = 1,
        Assigned = 2,
        UnderRepair = 3,
        Retired = 4
    }
}