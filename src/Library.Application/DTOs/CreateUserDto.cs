using System.ComponentModel.DataAnnotations;

namespace Library.Application.DTOs;

public class CreateUserDto
{
    [Required, StringLength(150)]
    public string Name { get; set; } = string.Empty;

    [Required, EmailAddress, StringLength(200)]
    public string Email { get; set; } = string.Empty;
}
