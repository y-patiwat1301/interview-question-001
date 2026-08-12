using InterviewQuestion.Api.DTOs;

namespace InterviewQuestion.Api.Services;

public interface IPersonService
{
    Task<CreatePersonResponse> CreateAsync(
        CreatePersonRequest request);
}