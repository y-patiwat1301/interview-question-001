using InterviewQuestion.Api.Models;

namespace InterviewQuestion.Api.Repositories;

public interface IPersonRepository
{
    Task<Person> AddAsync(Person person);

    Task<bool> OccupationExistsAsync(int occupationId);
}