using System;

namespace Umtb_Gaia.Models
{
    public class Statistics
    {
        public string OperationName { get; set; } = null!;

        public int CountThisMonth { get; set; }

        public DateTime Since { get; set; }
    }
}
