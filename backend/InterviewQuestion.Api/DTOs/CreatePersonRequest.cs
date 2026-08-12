using System.ComponentModel.DataAnnotations;

namespace InterviewQuestion.Api.DTOs;

public class CreatePersonRequest
{
    [Required(ErrorMessage = "First Name is required")]
    public string FirstName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Last Name is required")]
    public string LastName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email is required")]
    [EmailAddress(ErrorMessage = "Invalid Email format")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Phone is required")]
    [RegularExpression(
        @"^(0\d{1,2})-?\d{3,4}-?\d{4}$",
        ErrorMessage = "Invalid Phone format"
    )]
    public string Phone { get; set; } = string.Empty;

    [Required(ErrorMessage = "Profile is required")]
    public string ProfileBase64 { get; set; } = string.Empty;

    [Required(ErrorMessage = "Birth Day is required")]
    [RegularExpression(
        @"^\d{2}/\d{2}/\d{4}$",
        ErrorMessage = "Birth Day must be DD/MM/YYYY"
    )]
    public string BirthDay { get; set; } = string.Empty;

    [Range(
        1,
        int.MaxValue,
        ErrorMessage = "Occupation is required"
    )]
    public int OccupationId { get; set; }

    [Required(ErrorMessage = "Sex is required")]
    [RegularExpression(
        "^[MF]$",
        ErrorMessage = "Sex must be M or F"
    )]
    public string Sex { get; set; } = string.Empty;
}