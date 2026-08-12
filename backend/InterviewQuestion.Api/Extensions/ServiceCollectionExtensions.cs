using InterviewQuestion.Api.Repositories;
using InterviewQuestion.Api.Services;

namespace InterviewQuestion.Api.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApplicationServices(
        this IServiceCollection services)
    {
        // Person
        services.AddScoped<IPersonRepository, PersonRepository>();
        services.AddScoped<IPersonService, PersonService>();

        // Occupation
        services.AddScoped<IOccupationRepository, OccupationRepository>();
        services.AddScoped<IOccupationService, OccupationService>();

        return services;
    }
}