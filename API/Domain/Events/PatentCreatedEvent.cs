using System;
using System.Collections.Generic;

namespace Domain.Events
{
    public class PatentCreatedEvent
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
