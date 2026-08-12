using InterviewQuestion.Api.DTOs;

namespace InterviewQuestion.Api.Services;

public interface IOccupationService
{
    Task<List<OccupationResponse>> GetAllAsync();
}