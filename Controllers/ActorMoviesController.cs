using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Fall2025_Project3_ajgundrum.Data;
using Fall2025_Project3_ajgundrum.Models;

namespace Fall2025_Project3_ajgundrum.Controllers;

public class ActorMoviesController : Controller
{
    private readonly ApplicationDbContext _context;

    public ActorMoviesController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var actorMovies = await _context.ActorMovies.ToListAsync();
        var actorIds = actorMovies.Select(am => am.ActorId).Distinct().ToList();
        var movieIds = actorMovies.Select(am => am.MovieId).Distinct().ToList();
        var actors = await _context.Actors.Where(a => actorIds.Contains(a.Id)).ToListAsync();
        var movies = await _context.Movies.Where(m => movieIds.Contains(m.Id)).ToListAsync();
        
        var viewModel = actorMovies.Select(am => new ActorMovieIndexViewModel
        {
            Id = am.Id,
            ActorName = actors.FirstOrDefault(a => a.Id == am.ActorId)?.Name ?? "Unknown",
            MovieTitle = movies.FirstOrDefault(m => m.Id == am.MovieId)?.Title ?? "Unknown"
        }).ToList();
        
        return View(viewModel);
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var actorMovie = await _context.ActorMovies.FindAsync(id);
        if (actorMovie == null)
        {
            return NotFound();
        }

        return View(actorMovie);
    }

    public async Task<IActionResult> Create()
    {
        var viewModel = new ActorMovieCreateEditViewModel
        {
            ActorMovie = new ActorMovie(),
            Actors = await _context.Actors.ToListAsync(),
            Movies = await _context.Movies.ToListAsync()
        };
        return View(viewModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("ActorMovie")] ActorMovieCreateEditViewModel viewModel)
    {
        var existingRelationship = await _context.ActorMovies
            .FirstOrDefaultAsync(am => am.ActorId == viewModel.ActorMovie.ActorId && am.MovieId == viewModel.ActorMovie.MovieId);

        if (existingRelationship != null)
        {
            ModelState.AddModelError("", "This actor-movie relationship already exists.");
            viewModel.Actors = await _context.Actors.ToListAsync();
            viewModel.Movies = await _context.Movies.ToListAsync();
            return View(viewModel);
        }

        if (ModelState.IsValid)
        {
            _context.Add(viewModel.ActorMovie);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        viewModel.Actors = await _context.Actors.ToListAsync();
        viewModel.Movies = await _context.Movies.ToListAsync();
        return View(viewModel);
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var actorMovie = await _context.ActorMovies.FindAsync(id);
        if (actorMovie == null)
        {
            return NotFound();
        }

        var viewModel = new ActorMovieCreateEditViewModel
        {
            ActorMovie = actorMovie,
            Actors = await _context.Actors.ToListAsync(),
            Movies = await _context.Movies.ToListAsync()
        };
        return View(viewModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("ActorMovie")] ActorMovieCreateEditViewModel viewModel)
    {
        if (id != viewModel.ActorMovie.Id)
        {
            return NotFound();
        }

        var existingRelationship = await _context.ActorMovies
            .FirstOrDefaultAsync(am => am.ActorId == viewModel.ActorMovie.ActorId && 
                                     am.MovieId == viewModel.ActorMovie.MovieId && 
                                     am.Id != viewModel.ActorMovie.Id);

        if (existingRelationship != null)
        {
            ModelState.AddModelError("", "This actor-movie relationship already exists.");
            viewModel.Actors = await _context.Actors.ToListAsync();
            viewModel.Movies = await _context.Movies.ToListAsync();
            return View(viewModel);
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(viewModel.ActorMovie);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ActorMovieExists(viewModel.ActorMovie.Id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }
            return RedirectToAction(nameof(Index));
        }

        viewModel.Actors = await _context.Actors.ToListAsync();
        viewModel.Movies = await _context.Movies.ToListAsync();
        return View(viewModel);
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var actorMovie = await _context.ActorMovies.FindAsync(id);
        if (actorMovie == null)
        {
            return NotFound();
        }

        return View(actorMovie);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var actorMovie = await _context.ActorMovies.FindAsync(id);
        if (actorMovie != null)
        {
            _context.ActorMovies.Remove(actorMovie);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool ActorMovieExists(int id)
    {
        return _context.ActorMovies.Any(e => e.Id == id);
    }
}
