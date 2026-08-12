using InterviewQuestion.Api.Models;

namespace InterviewQuestion.Api.Repositories;

public interface IOccupationRepository
{
    Task<List<Occupation>> GetAllAsync();
}