using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class PatentInventor
    {
        public int PatentId { get; set; }
        public Patent Patent { get; set; } = null!;
        public int InventorId { get; set; }
        public Inventor Inventor { get; set; } = null!;
    }
}