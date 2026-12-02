namespace FilmLogg.ViewModels;

public class MovieOverviewRow
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public int ReleaseYear { get; set; }
    public int RuntimeMinutes { get; set; }
    public string StudioName { get; set; } = string.Empty;
    public long ActorCount { get; set; }
}