using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Fall2025_Project3_ajgundrum.Data;
using Fall2025_Project3_ajgundrum.Models;
using Fall2025_Project3_ajgundrum.Services;

namespace Fall2025_Project3_ajgundrum.Controllers;

public class MoviesController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly IAIService _aiService;

    public MoviesController(ApplicationDbContext context, IAIService aiService)
    {
        _context = context;
        _aiService = aiService;
    }

    public async Task<IActionResult> Index()
    {
        var movies = await _context.Movies.ToListAsync();
        return View(movies);
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var movie = await _context.Movies.FindAsync(id);
        if (movie == null)
        {
            return NotFound();
        }

        var actorMovies = await _context.ActorMovies.Where(am => am.MovieId == id).ToListAsync();
        var actorIds = actorMovies.Select(am => am.ActorId).ToList();
        var actors = await _context.Actors.Where(a => actorIds.Contains(a.Id)).ToListAsync();
        
        var reviews = await _aiService.GenerateMovieReviewsAsync(movie.Title);
        var sentiments = reviews.Select(r => r.Sentiment).ToList();
        var averageSentiment = _aiService.CalculateAverageSentiment(sentiments);

        var viewModel = new MovieDetailsViewModel
        {
            Movie = movie,
            Actors = actors,
            Reviews = reviews,
            AverageSentiment = averageSentiment
        };

        return View(viewModel);
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,Title,ImdbLink,Genre,Year")] Movie movie, IFormFile posterFile)
    {
        ModelState.Remove("posterFile");
        ModelState.Remove("Poster");

        if (!ModelState.IsValid)
        {
            return View(movie);
        }

        if (posterFile != null && posterFile.Length > 0)
        {
            using var memoryStream = new MemoryStream();
            await posterFile.CopyToAsync(memoryStream);
            movie.Poster = memoryStream.ToArray();
        }

        _context.Add(movie);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var movie = await _context.Movies.FindAsync(id);
        if (movie == null)
        {
            return NotFound();
        }
        return View(movie);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Title,ImdbLink,Genre,Year")] Movie movie, IFormFile posterFile)
    {
        if (id != movie.Id)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            return View(movie);
        }

        try
        {
            var existingMovie = await _context.Movies.FindAsync(id);
            if (existingMovie == null)
            {
                return NotFound();
            }

            existingMovie.Title = movie.Title;
            existingMovie.ImdbLink = movie.ImdbLink;
            existingMovie.Genre = movie.Genre;
            existingMovie.Year = movie.Year;

            if (posterFile != null && posterFile.Length > 0)
            {
                using var memoryStream = new MemoryStream();
                await posterFile.CopyToAsync(memoryStream);
                existingMovie.Poster = memoryStream.ToArray();
            }

            _context.Update(existingMovie);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!MovieExists(movie.Id))
            {
                return NotFound();
            }
            else
            {
                throw;
            }
        }
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var movie = await _context.Movies.FindAsync(id);
        if (movie == null)
        {
            return NotFound();
        }

        return View(movie);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var movie = await _context.Movies.FindAsync(id);
        if (movie != null)
        {
            var actorMovies = await _context.ActorMovies
                .Where(am => am.MovieId == id)
                .ToListAsync();
            _context.ActorMovies.RemoveRange(actorMovies);
            
            _context.Movies.Remove(movie);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool MovieExists(int id)
    {
        return _context.Movies.Any(e => e.Id == id);
    }
}
