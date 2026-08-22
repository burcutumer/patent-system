using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace API.Domain.DTOs
{
    public class PatentDTO
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string PatentNumber { get; set; } = string.Empty;
        public DateTime? ApplicationDate { get; set; }

    }
}