using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Fall2025_Project3_ajgundrum.Data;
using Fall2025_Project3_ajgundrum.Models;
using Fall2025_Project3_ajgundrum.Services;

namespace Fall2025_Project3_ajgundrum.Controllers;

public class ActorsController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly IAIService _aiService;

    public ActorsController(ApplicationDbContext context, IAIService aiService)
    {
        _context = context;
        _aiService = aiService;
    }

    public async Task<IActionResult> Index()
    {
        var actors = await _context.Actors.ToListAsync();
        return View(actors);
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var actor = await _context.Actors.FindAsync(id);
        if (actor == null)
        {
            return NotFound();
        }

        var actorMovies = await _context.ActorMovies.Where(am => am.ActorId == id).ToListAsync();
        var movieIds = actorMovies.Select(am => am.MovieId).ToList();
        var movies = await _context.Movies.Where(m => movieIds.Contains(m.Id)).ToListAsync();
        
        var tweets = await _aiService.GenerateActorTweetsAsync(actor.Name);
        var sentiments = tweets.Select(t => t.Sentiment).ToList();
        var averageSentiment = _aiService.CalculateAverageSentiment(sentiments);

        var viewModel = new ActorDetailsViewModel
        {
            Actor = actor,
            Movies = movies,
            Tweets = tweets,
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
    public async Task<IActionResult> Create([Bind("Id,Name,Gender,Age,ImdbLink")] Actor actor, IFormFile photoFile)
    {
        ModelState.Remove("photoFile");
        ModelState.Remove("Photo");

        if (!ModelState.IsValid)
        {
            return View(actor);
        }

        if (photoFile != null && photoFile.Length > 0)
        {
            using var memoryStream = new MemoryStream();
            await photoFile.CopyToAsync(memoryStream);
            actor.Photo = memoryStream.ToArray();
        }

        _context.Add(actor);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var actor = await _context.Actors.FindAsync(id);
        if (actor == null)
        {
            return NotFound();
        }
        return View(actor);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Name,Gender,Age,ImdbLink")] Actor actor, IFormFile photoFile)
    {
        if (id != actor.Id)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            return View(actor);
        }

        try
        {
            var existingActor = await _context.Actors.FindAsync(id);
            if (existingActor == null)
            {
                return NotFound();
            }

            existingActor.Name = actor.Name;
            existingActor.Gender = actor.Gender;
            existingActor.Age = actor.Age;
            existingActor.ImdbLink = actor.ImdbLink;

            if (photoFile != null && photoFile.Length > 0)
            {
                using var memoryStream = new MemoryStream();
                await photoFile.CopyToAsync(memoryStream);
                existingActor.Photo = memoryStream.ToArray();
            }

            _context.Update(existingActor);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!ActorExists(actor.Id))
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

        var actor = await _context.Actors.FindAsync(id);
        if (actor == null)
        {
            return NotFound();
        }

        return View(actor);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var actor = await _context.Actors.FindAsync(id);
        if (actor != null)
        {
            var actorMovies = await _context.ActorMovies
                .Where(am => am.ActorId == id)
                .ToListAsync();
            _context.ActorMovies.RemoveRange(actorMovies);
            
            _context.Actors.Remove(actor);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool ActorExists(int id)
    {
        return _context.Actors.Any(e => e.Id == id);
    }
}
