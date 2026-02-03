using System.ComponentModel.DataAnnotations;

namespace Umtb_Gaia.Models
{
    public class Operation
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = null!;

        [Required]
        public string Script { get; set; } = null!;
    }
}
