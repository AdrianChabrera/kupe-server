using System.ComponentModel.DataAnnotations;
using KupeServer.Api.Features.Users.Dtos;

namespace KupeServer.Api.Features.Auth.Dtos;

public class CompleteRegistrationDto : EditProfileRequestDto
{
    [Required(ErrorMessage = "Registration token is required.")]
    public string RegistrationToken { get; set; } = string.Empty;
}
