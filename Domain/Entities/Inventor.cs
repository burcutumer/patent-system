using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class Inventor
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public ICollection<PatentInventor> PatentInventors { get; set; } = new List<PatentInventor>();
    }
}