using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class Patent
    {
        public int Id { get; set; }
        public string Title { get; set; } = "";
        public string PatentNumber { get; set; } = "";
        public DateTime ApplicationDate { get; set; }
        public ICollection<PatentApplicant> PatentApplicants { get; set; } = new List<PatentApplicant>();
        public ICollection<PatentInventor> PatentInventors { get; set; } = new List<PatentInventor>();
        public ICollection<PatentTechnology> PatentTechnologies { get; set; } = new List<PatentTechnology>();
    }
}