// File: SSOService.Application/Services/DivisionService.cs
using Microsoft.EntityFrameworkCore;
using SSOService.Application.DTOs.Division;
using SSOService.Domain.Entities;
using SSOService.Infrastructure.Data;

namespace SSOService.Application.Services
{
    public class DivisionService
    {
        private readonly SSODbContext _context;

        public DivisionService(SSODbContext context)
        {
            _context = context;
        }

        // GET ALL DIVISIONS
        public async Task<List<DivisionResponseDto>> GetAllDivisionsAsync()
        {
            return await _context.Divisions
                .Select(d => new DivisionResponseDto
                {
                    DivisionId = d.DivisionId,
                    DivisionName = d.DivisionName,
                    Description = d.Description
                }).ToListAsync();
        }

        // GET DIVISION BY ID
        public async Task<DivisionResponseDto?> GetDivisionByIdAsync(int divisionId)
        {
            var division = await _context.Divisions.FindAsync(divisionId);
            if (division == null) return null;

            return new DivisionResponseDto
            {
                DivisionId = division.DivisionId,
                DivisionName = division.DivisionName,
                Description = division.Description
            };
        }

        // ADD NEW DIVISION
        public async Task<DivisionResponseDto> AddDivisionAsync(CreateDivisionDto dto)
        {
            var division = new Division
            {
                DivisionName = dto.DivisionName,
                Description = dto.Description
            };

            _context.Divisions.Add(division);
            await _context.SaveChangesAsync();

            return new DivisionResponseDto
            {
                DivisionId = division.DivisionId, // auto-generated
                DivisionName = division.DivisionName,
                Description = division.Description
            };
        }

        // UPDATE DIVISION
        public async Task<DivisionResponseDto?> UpdateDivisionAsync(int id, CreateDivisionDto dto)
        {
            var division = await _context.Divisions.FindAsync(id);
            if (division == null) return null;

            division.DivisionName = dto.DivisionName;
            division.Description = dto.Description;

            await _context.SaveChangesAsync();

            return new DivisionResponseDto
            {
                DivisionId = division.DivisionId,
                DivisionName = division.DivisionName,
                Description = division.Description
            };
        }

        // DELETE DIVISION
        public async Task<bool> DeleteDivisionAsync(int id)
        {
            var division = await _context.Divisions.FindAsync(id);
            if (division == null) return false;

            _context.Divisions.Remove(division);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
