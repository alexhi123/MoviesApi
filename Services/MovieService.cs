using Microsoft.EntityFrameworkCore;
using MoviesApi.Data;
using MoviesApi.Entities;

namespace MoviesApi.Services
{
    public class MovieService : IMovieService
    {
        private readonly MoviesContext _context;
        private readonly string _appName;
        private readonly string _version;

        public MovieService(MoviesContext context, IConfiguration config)
        {
            _context = context;
            _appName = config["MovieAppSettings:AppName"] ?? "Movie Database";
            _version = config["MovieAppSettings:Version"] ?? "1.0";
        }

        public async Task<IEnumerable<Movie>> GetAllMoviesAsync()
        {
            return await _context.Movies
                .OrderByDescending(m => m.Rating)
                .ToListAsync();
        }

        public async Task<Movie?> GetMovieByIdAsync(int id)
        {
            return await _context.Movies
                .FirstOrDefaultAsync(m => m.MovieId == id);
        }

        public async Task<IEnumerable<Movie>> GetMoviesByGenreAsync(string genre)
        {
            return await _context.Movies
                .Where(m => m.Genre.Contains(genre, StringComparison.OrdinalIgnoreCase))
                .OrderByDescending(m => m.Rating)
                .ToListAsync();
        }

        public async Task<IEnumerable<Movie>> GetTopRatedMoviesAsync(int count)
        {
            return await _context.Movies
                .OrderByDescending(m => m.Rating)
                .Take(count)
                .ToListAsync();
        }

        public string FormatMovieInfo(Movie movie)
        {
            return $"{movie.Title} ({movie.Year}) — {movie.Genre}, Рейтинг: {movie.Rating}/10";
        }

        public string GetFormattedRating(decimal rating)
        {
            if (rating >= 9.0m) return $"⭐ {rating}/10 (Шедевр)";
            if (rating >= 7.5m) return $"👍 {rating}/10 (Хорошо)";
            if (rating >= 6.0m) return $"👌 {rating}/10 (Средне)";
            return $"👎 {rating}/10 (Плохо)";
        }

        public string GetAppInfo()
        {
            return $"{_appName} v{_version}";
        }
    }
}