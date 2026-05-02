using MoviesApi.Entities;

namespace MoviesApi.Services
{
    public interface IMovieService
    {
        Task<IEnumerable<Movie>> GetAllMoviesAsync();
        Task<Movie?> GetMovieByIdAsync(int id);
        Task<IEnumerable<Movie>> GetMoviesByGenreAsync(string genre);
        Task<IEnumerable<Movie>> GetTopRatedMoviesAsync(int count);
        string FormatMovieInfo(Movie movie);
        string GetAppInfo();
        string GetFormattedRating(decimal rating);
    }
}