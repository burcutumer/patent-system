using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Domain.DTOs;
using Domain.Entities;

namespace API.Domain.DTOs
{
    public static class PatentMappingExtensions
    {
        public static PatentSearchDTO ToPatentSearchDTO(this Patent patent)
    {
        return new PatentSearchDTO
        {
            Id = patent.Id,
            Title = patent.Title,
            PatentNumber = patent.PatentNumber,
            ApplicationDate = patent.ApplicationDate,
            PatentApplicants = patent.PatentApplicants
            .Select(p => p.Applicant.Name)
            .ToList(),
            PatentInventors = patent.PatentInventors
            .Select(p => p.Inventor.Name)
            .ToList(),
            PatentTechnologies = patent.PatentTechnologies
            .Select(p => p.Technology.Name)
            .ToList()
        };
    }
}
}