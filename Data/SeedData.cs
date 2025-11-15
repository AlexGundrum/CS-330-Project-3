using Fall2025_Project3_ajgundrum.Models;

namespace Fall2025_Project3_ajgundrum.Data;

public static class SeedData
{
    public static async Task Initialize(ApplicationDbContext context)
    {
        if (context.Movies.Any() || context.Actors.Any())
        {
            return;
        }

        var movies = new List<Movie>
        {
            new Movie
            {
                Title = "Ender's Game",
                Genre = "Action, Adventure, Sci-Fi",
                Year = 2013,
                ImdbLink = "https://www.imdb.com/title/tt1731141/"
            },
            new Movie
            {
                Title = "Iron Man",
                Genre = "Action, Adventure, Sci-Fi",
                Year = 2008,
                ImdbLink = "https://www.imdb.com/title/tt0371746/"
            },
            new Movie
            {
                Title = "Zombieland",
                Genre = "Adventure, Comedy, Horror",
                Year = 2009,
                ImdbLink = "https://www.imdb.com/title/tt1156398/"
            }
        };

        context.Movies.AddRange(movies);
        await context.SaveChangesAsync();

        var actors = new List<Actor>
        {
            new Actor
            {
                Name = "Asa Butterfield",
                Gender = "Male",
                Age = 27,
                ImdbLink = "https://www.imdb.com/name/nm2633535/"
            },
            new Actor
            {
                Name = "Harrison Ford",
                Gender = "Male",
                Age = 81,
                ImdbLink = "https://www.imdb.com/name/nm0000148/"
            },
            new Actor
            {
                Name = "Hailee Steinfeld",
                Gender = "Female",
                Age = 27,
                ImdbLink = "https://www.imdb.com/name/nm2794962/"
            },
            new Actor
            {
                Name = "Robert Downey Jr.",
                Gender = "Male",
                Age = 59,
                ImdbLink = "https://www.imdb.com/name/nm0000375/"
            },
            new Actor
            {
                Name = "Terrence Howard",
                Gender = "Male",
                Age = 55,
                ImdbLink = "https://www.imdb.com/name/nm0005024/"
            },
            new Actor
            {
                Name = "Gwyneth Paltrow",
                Gender = "Female",
                Age = 51,
                ImdbLink = "https://www.imdb.com/name/nm0000569/"
            },
            new Actor
            {
                Name = "Jesse Eisenberg",
                Gender = "Male",
                Age = 40,
                ImdbLink = "https://www.imdb.com/name/nm0251986/"
            },
            new Actor
            {
                Name = "Woody Harrelson",
                Gender = "Male",
                Age = 62,
                ImdbLink = "https://www.imdb.com/name/nm0000437/"
            },
            new Actor
            {
                Name = "Emma Stone",
                Gender = "Female",
                Age = 35,
                ImdbLink = "https://www.imdb.com/name/nm1297015/"
            }
        };

        context.Actors.AddRange(actors);
        await context.SaveChangesAsync();

        var actorMovies = new List<ActorMovie>
        {
            new ActorMovie { ActorId = actors[0].Id, MovieId = movies[0].Id }, 
            new ActorMovie { ActorId = actors[1].Id, MovieId = movies[0].Id }, 
            new ActorMovie { ActorId = actors[2].Id, MovieId = movies[0].Id },  
            new ActorMovie { ActorId = actors[3].Id, MovieId = movies[1].Id },
            new ActorMovie { ActorId = actors[4].Id, MovieId = movies[1].Id },
            new ActorMovie { ActorId = actors[5].Id, MovieId = movies[1].Id },
            new ActorMovie { ActorId = actors[6].Id, MovieId = movies[2].Id },
            new ActorMovie { ActorId = actors[7].Id, MovieId = movies[2].Id },
            new ActorMovie { ActorId = actors[8].Id, MovieId = movies[2].Id },
        };

        context.ActorMovies.AddRange(actorMovies);
        await context.SaveChangesAsync();
    }
}
