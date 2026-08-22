using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Domain.DTOs
{
    public class PatentCreateDTO
    {
        public string Title { get; set; } = string.Empty;
        public string PatentNumber { get; set; } = string.Empty;

        public List<string> PatentApplicants { get; set; } = new();
        public List<string> PatentInventors { get; set; } = new();
        public List<string> PatentTechnologies { get; set; } = new();
    }
}