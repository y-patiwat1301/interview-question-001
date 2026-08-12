using InterviewQuestion.Api.Data;
using InterviewQuestion.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace InterviewQuestion.Api.Repositories;

public class PersonRepository : IPersonRepository
{
    private readonly AppDbContext _dbContext;

    public PersonRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<Person> AddAsync(Person person)
    {
        _dbContext.Persons.Add(person);

        await _dbContext.SaveChangesAsync();

        return person;
    }

    public async Task<bool> OccupationExistsAsync(
        int occupationId)
    {
        return await _dbContext.Occupations
            .AnyAsync(x =>
                x.Id == occupationId &&
                x.IsActive);
    }
}