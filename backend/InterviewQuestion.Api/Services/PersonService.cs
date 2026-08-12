using InterviewQuestion.Api.DTOs;
using InterviewQuestion.Api.Models;
using InterviewQuestion.Api.Repositories;
using System.Globalization;

namespace InterviewQuestion.Api.Services;

public class PersonService : IPersonService
{
    private readonly IPersonRepository _personRepository;

    public PersonService(
        IPersonRepository personRepository)
    {
        _personRepository = personRepository;
    }

    public async Task<CreatePersonResponse> CreateAsync(
        CreatePersonRequest request)
    {
        // ตรวจสอบ Occupation จาก Database
        var occupationExists =
            await _personRepository.OccupationExistsAsync(
                request.OccupationId);

        if (!occupationExists)
        {
            throw new ArgumentException(
                "Occupation not found");
        }

        // แปลง BirthDay
        if (!DateOnly.TryParseExact(
                request.BirthDay,
                "dd/MM/yyyy",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out var birthDay))
        {
            throw new ArgumentException(
                "Invalid Birth Day");
        }

        var person = new Person
        {
            FirstName = request.FirstName.Trim(),
            LastName = request.LastName.Trim(),
            Email = request.Email.Trim(),
            Phone = request.Phone.Trim(),

            ProfileBase64 = request.ProfileBase64,

            BirthDay = birthDay,

            OccupationId = request.OccupationId,

            Sex = request.Sex,

            CreateDate = DateTime.Now
        };

        var createdPerson =
            await _personRepository.AddAsync(person);

        return new CreatePersonResponse
        {
            Id = createdPerson.Id,
            Message = "save data success"
        };
    }
}