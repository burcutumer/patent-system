using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class PatentApplicant
    {
        public int PatentId { get; set; }
        public Patent Patent { get; set; } = null!;
        public int ApplicantId { get; set; }
        public Applicant Applicant { get; set; } = null!;
    }
}