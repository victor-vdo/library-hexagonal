using System.ComponentModel.DataAnnotations;

namespace Library.Application.DTOs;

public class CreateBookDto
{
    [Required, StringLength(200)]
    public string Title { get; set; } = string.Empty;

    [Required, StringLength(150)]
    public string Author { get; set; } = string.Empty;

    [Required, StringLength(20)]
    public string ISBN { get; set; } = string.Empty;

    [Range(1450, 2100)]
    public int Year { get; set; }
}
