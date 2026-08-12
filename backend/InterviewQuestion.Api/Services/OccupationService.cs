using InterviewQuestion.Api.DTOs;
using InterviewQuestion.Api.Repositories;

namespace InterviewQuestion.Api.Services;

public class OccupationService : IOccupationService
{
    private readonly IOccupationRepository _repository;

    public OccupationService(IOccupationRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<OccupationResponse>> GetAllAsync()
    {
        var occupations = await _repository.GetAllAsync();

        return occupations
            .Select(x => new OccupationResponse
            {
                Id = x.Id,
                Name = x.Name
            })
            .ToList();
    }
}