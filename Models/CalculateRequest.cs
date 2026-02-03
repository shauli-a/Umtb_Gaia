namespace Umtb_Gaia.Models
{
    public class CalculateRequest
    {
        public string OperationName { get; set; } = null!;
        public string? FieldA { get; set; }
        public string? FieldB { get; set; }
    }
}
