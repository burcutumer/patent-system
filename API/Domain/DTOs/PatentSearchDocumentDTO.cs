using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Domain.DTOs
{
    public class PatentSearchDTO
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string PatentNumber { get; set; } = string.Empty;
        public DateTime? ApplicationDate { get; set; }

        public List<string> PatentApplicants { get; set; } = new();
        public List<string> PatentInventors { get; set; } = new();
        public List<string> PatentTechnologies { get; set; } = new();
    }
}