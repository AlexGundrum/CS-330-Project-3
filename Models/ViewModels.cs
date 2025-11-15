namespace Fall2025_Project3_ajgundrum.Models;

public class MovieDetailsViewModel
{
    public Movie Movie { get; set; } = null!;
    public List<Actor> Actors { get; set; } = new List<Actor>();
    public List<ReviewSentiment> Reviews { get; set; } = new List<ReviewSentiment>();
    public string AverageSentiment { get; set; } = string.Empty;
}

public class ActorDetailsViewModel
{
    public Actor Actor { get; set; } = null!;
    public List<Movie> Movies { get; set; } = new List<Movie>();
    public List<TweetSentiment> Tweets { get; set; } = new List<TweetSentiment>();
    public string AverageSentiment { get; set; } = string.Empty;
}

public class ReviewSentiment
{
    public string Review { get; set; } = string.Empty;
    public string Sentiment { get; set; } = string.Empty;
}

public class TweetSentiment
{
    public string Tweet { get; set; } = string.Empty;
    public string Sentiment { get; set; } = string.Empty;
}

public class ActorMovieCreateEditViewModel
{
    public ActorMovie ActorMovie { get; set; } = null!;
    public List<Actor> Actors { get; set; } = new List<Actor>();
    public List<Movie> Movies { get; set; } = new List<Movie>();
}

public class ActorMovieIndexViewModel
{
    public int Id { get; set; }
    public string ActorName { get; set; } = string.Empty;
    public string MovieTitle { get; set; } = string.Empty;
}

