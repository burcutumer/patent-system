using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class PatentTechnology
    {
        public int PatentId { get; set; }
        public Patent Patent { get; set; } = null!;
        public int TechnologyId { get; set; }
        public Technology Technology { get; set; } = null!;
    }
}