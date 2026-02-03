using System.ComponentModel.DataAnnotations;

namespace Umtb_Gaia.Models
{
    public class OperationHistory
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string OperationName { get; set; } = null!;

        public string? FieldA { get; set; }

        public string? FieldB { get; set; }

        public string? Result { get; set; }

        public DateTime ExecutionDate { get; set; } = DateTime.Now;
    }
}
