using InterviewQuestion.Api.Data;
using InterviewQuestion.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace InterviewQuestion.Api.Repositories;

public class OccupationRepository : IOccupationRepository
{
    private readonly AppDbContext _context;

    public OccupationRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Occupation>> GetAllAsync()
    {
        return await _context.Occupations
            .AsNoTracking()
            .Where(x => x.IsActive)
            .OrderBy(x => x.Id)
            .ToListAsync();
    }
}