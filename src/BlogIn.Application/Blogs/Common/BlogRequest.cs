using System.ComponentModel.DataAnnotations;

namespace BlogIn.Application.Blogs.Common;

public record BlogRequest
{
    [Required]
    [MaxLength(30)]
    public string Name { get; set; }
}
