using APBD05_Hospital_ERD.Data;
using APBD05_Hospital_ERD.DTOs;
using APBD05_Hospital_ERD.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace APBD05_Hospital_ERD.Controllers;

[ApiController]
[Route("api/patients")]
public class PatientsController : ControllerBase
{
    private readonly DatabaseContext _context;

    public PatientsController(DatabaseContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> GetPatients([FromQuery] string? search)
    {
        var query = _context.Patients
            .Include(p => p.Admissions).ThenInclude(a => a.Ward)
            .Include(p => p.BedAssignments).ThenInclude(ba => ba.Bed).ThenInclude(b => b.BedType)
            .Include(p => p.BedAssignments).ThenInclude(ba => ba.Bed).ThenInclude(b => b.Room).ThenInclude(r => r.Ward)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(p =>
                EF.Functions.Like(p.FirstName, $"%{search}%") ||
                EF.Functions.Like(p.LastName, $"%{search}%"));
        }

        var patients = await query.ToListAsync();

        var result = patients.Select(p => new PatientGetDto
        {
            Pesel     = p.Pesel,
            FirstName = p.FirstName,
            LastName  = p.LastName,
            Age       = p.Age,
            Sex       = p.Sex ? "Male" : "Female",
            Admissions = p.Admissions.Select(a => new AdmissionDto
            {
                Id            = a.Id,
                AdmissionDate = a.AdmissionDate,
                DischargeDate = a.DischargeDate,
                Ward = new WardDto
                {
                    Id          = a.Ward.Id,
                    Name        = a.Ward.Name,
                    Description = a.Ward.Description
                }
            }).ToList(),
            BedAssignments = p.BedAssignments.Select(ba => new BedAssignmentDto
            {
                Id   = ba.Id,
                From = ba.From,
                To   = ba.To,
                Bed  = new BedDto
                {
                    Id      = ba.Bed.Id,
                    BedType = new BedTypeDto
                    {
                        Id          = ba.Bed.BedType.Id,
                        Name        = ba.Bed.BedType.Name,
                        Description = ba.Bed.BedType.Description
                    },
                    Room = new RoomDto
                    {
                        Id    = ba.Bed.Room.Id,
                        HasTv = ba.Bed.Room.HasTv,
                        Ward  = new WardDto
                        {
                            Id          = ba.Bed.Room.Ward.Id,
                            Name        = ba.Bed.Room.Ward.Name,
                            Description = ba.Bed.Room.Ward.Description
                        }
                    }
                }
            }).ToList()
        });

        return Ok(result);
    }

    [HttpPost("{pesel}/bedassignments")]
    public async Task<IActionResult> AddBedAssignment(string pesel, [FromBody] BedAssignmentPostDto dto)
    {
        if (!await _context.Patients.AnyAsync(p => p.Pesel == pesel))
            return NotFound($"Pacjent o PESEL '{pesel}' nie istnieje.");

        var ward = await _context.Wards.FirstOrDefaultAsync(w => w.Name == dto.Ward);
        if (ward is null)
            return NotFound($"Oddział '{dto.Ward}' nie istnieje.");

        if (!await _context.BedTypes.AnyAsync(bt => bt.Name == dto.BedType))
            return NotFound($"Typ łóżka '{dto.BedType}' nie istnieje.");

        var freeBed = await _context.Beds
            .Where(b => b.BedType.Name == dto.BedType && b.Room.WardId == ward.Id)
            .Where(b => !b.BedAssignments.Any(ba =>
                (dto.To == null || dto.To > ba.From) &&
                (ba.To  == null || dto.From < ba.To)))
            .FirstOrDefaultAsync();

        if (freeBed is null)
            return NotFound($"Brak wolnego łóżka typu '{dto.BedType}' w oddziale '{dto.Ward}' w podanym przedziale czasowym.");

        var assignment = new BedAssignment
        {
            PatientPesel = pesel,
            BedId        = freeBed.Id,
            From         = dto.From,
            To           = dto.To
        };

        _context.BedAssignments.Add(assignment);
        await _context.SaveChangesAsync();

        return Created($"api/patients/{pesel}/bedassignments", new { assignment.Id });
    }
}