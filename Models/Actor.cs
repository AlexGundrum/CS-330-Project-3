using System.ComponentModel.DataAnnotations;

namespace Fall2025_Project3_ajgundrum.Models;

public class Actor
{
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [StringLength(10)]
    public string Gender { get; set; } = string.Empty;

    [Required]
    [Range(1, 120)]
    public int Age { get; set; }

    [Required]
    [Url]
    public string ImdbLink { get; set; } = string.Empty;

    public byte[]? Photo { get; set; }

    public ICollection<ActorMovie> ActorMovies { get; set; } = new List<ActorMovie>();
}

