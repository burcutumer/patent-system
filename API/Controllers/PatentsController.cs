using System;
using Microsoft.AspNetCore.Mvc;
using Application.DB;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Domain.DTOs;
using API.Domain.DTOs;
using Domain.Events;
using MassTransit;

namespace API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PatentsController : ControllerBase
{
    private readonly AppDbContext context;
    private readonly IPublishEndpoint publishEndpoint;

    public PatentsController(AppDbContext context, IPublishEndpoint publishEndpoint)
    {
        this.context = context;
        this.publishEndpoint = publishEndpoint;
    }

    [HttpGet]
    public async Task<IActionResult> GetPatents()
    {
        var patents = await context.Patents
        .Select(p => new PatentSearchDTO
        {
            Id = p.Id,
            Title = p.Title,
            PatentNumber = p.PatentNumber,
            ApplicationDate = p.ApplicationDate,
            PatentApplicants = p.PatentApplicants
            .Select(pa => pa.Applicant.Name).ToList(),
            PatentInventors = p.PatentInventors
            .Select(pi => pi.Inventor.Name)
            .ToList(),
            PatentTechnologies = p.PatentTechnologies
            .Select(pt => pt.Technology.Name)
            .ToList()
        })
        .ToListAsync();

        return Ok(patents);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetPatent(int id)
    {
        var patent = await context.Patents
        .Where(p => p.Id == id)
        .Select(p => new PatentSearchDTO
        {
            Id = p.Id,
            Title = p.Title,
            PatentNumber = p.PatentNumber,
            ApplicationDate = p.ApplicationDate,
            PatentApplicants = p.PatentApplicants
            .Select(pa => pa.Applicant.Name)
            .ToList(),
            PatentInventors = p.PatentInventors
            .Select(pi => pi.Inventor.Name)
            .ToList(),
            PatentTechnologies = p.PatentTechnologies
            .Select(pt => pt.Technology.Name)
            .ToList()
        })
        .FirstOrDefaultAsync();

        if (patent == null)
        {
            return NotFound();
        }

        return Ok(patent);
    }

    [HttpPost]
    public async Task<IActionResult> CreatePatent([FromBody] PatentCreateDTO createDTO)
    {
        var patent = new Patent
        {
            Title = createDTO.Title,
            PatentNumber = createDTO.PatentNumber,
            ApplicationDate = DateTime.UtcNow,
        };

        foreach (var name in createDTO.PatentApplicants.Distinct())
        {
            var applicant = await context.Applicants.FirstOrDefaultAsync(a => a.Name == name);
            if (applicant == null)
            {
                applicant = new Applicant
                {
                    Name = name
                };
            }
            patent.PatentApplicants.Add(new PatentApplicant { Applicant = applicant });
        }

        foreach (var inventorName in createDTO.PatentInventors.Distinct())
        {
            var inventor = await context.Inventors.FirstOrDefaultAsync(i => i.Name == inventorName);
            if (inventor == null)
            {
                inventor = new Inventor
                {
                    Name = inventorName
                };
            }
            patent.PatentInventors.Add(new PatentInventor { Inventor = inventor });
        }

        foreach (var name in createDTO.PatentTechnologies.Distinct())
        {
            var technology = await context.Technologies.FirstOrDefaultAsync(t => t.Name == name);
            if (technology == null)
            {
                technology = new Technology
                {
                    Name = name
                };
            }
            patent.PatentTechnologies.Add(new PatentTechnology { Technology = technology });
        }

        context.Patents.Add(patent);
        await context.SaveChangesAsync();

        var dto = patent.ToPatentSearchDTO();

        await publishEndpoint.Publish(new PatentCreatedEvent
        {
            Id = dto.Id,
            Title = dto.Title,
            PatentNumber = dto.PatentNumber,
            ApplicationDate = dto.ApplicationDate,
            PatentApplicants = dto.PatentApplicants,
            PatentInventors = dto.PatentInventors,
            PatentTechnologies = dto.PatentTechnologies
        });

        return Ok(dto);
    }
}

