using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Modsen_Edu.DTOs
{
    public class UploadMaterialRequest
    {
        [Required]
        [StringLength(200)]
        public required string Title { get; set; }

        [Required]
        [Range(1, int.MaxValue)]
        [DefaultValue(1)]
        public int? OrderNumber { get; set; }

        [Required]
        [EnumDataType(typeof(MaterialType))]
        public MaterialType? MaterialType { get; set; }

        [Required]
        public required IFormFile File { get; set; }
    }
}
