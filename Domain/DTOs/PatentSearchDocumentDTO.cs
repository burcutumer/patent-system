using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Domain.DTOs
{
    public class PatentSearchDocumentDTO
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string PatentNumber { get; set; } = string.Empty;
        public DateTime? ApplicationDate { get; set; }

        public List<string> Applicants { get; set; } = new();
        public List<string> Inventors { get; set; } = new();
        public List<string> Technologies { get; set; } = new();
        public List<string> Products { get; set; } = new();
    }
}