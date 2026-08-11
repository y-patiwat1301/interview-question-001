namespace InterviewQuestion.Api.Models;

public class Person
{
    public long Id { get; set; }

    public string FirstName { get; set; } = string.Empty;

    public string LastName { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string Phone { get; set; } = string.Empty;

    public string ProfileBase64 { get; set; } = string.Empty;

    public DateOnly BirthDay { get; set; }

    public int OccupationId { get; set; }

    public string Sex { get; set; } = string.Empty;

    public DateTime CreateDate { get; set; }

    public DateTime? UpdateDate { get; set; }
}