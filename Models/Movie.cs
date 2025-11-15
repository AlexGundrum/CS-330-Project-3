using System.ComponentModel.DataAnnotations;

namespace Fall2025_Project3_ajgundrum.Models;

public class Movie
{
    public int Id { get; set; }

    [Required]
    [StringLength(200)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [Url]
    public string ImdbLink { get; set; } = string.Empty;

    [Required]
    [StringLength(50)]
    public string Genre { get; set; } = string.Empty;

    [Required]
    [Range(1900, 2030)]
    public int Year { get; set; }

    public byte[]? Poster { get; set; }

    public ICollection<ActorMovie> ActorMovies { get; set; } = new List<ActorMovie>();
}

