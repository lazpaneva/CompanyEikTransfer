using System.Collections.Generic;

namespace CompanyEikTransfer.Models
{
    public class ProcessingResult
    {
        public List<CompanyRecord> Added { get; set; } = new();
        public List<CompanyRecord> Deleted { get; set; } = new();
        public List<CompanyRecord> Identical { get; set; } = new();
        public List<string> Warnings { get; set; } = new();
    }
}
