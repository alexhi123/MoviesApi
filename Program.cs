using Microsoft.EntityFrameworkCore;
using MoviesApi.Data;
using MoviesApi.Services;

var builder = WebApplication.CreateBuilder(args);

// ===== 1. Настройка базы данных =====
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<MoviesContext>(options =>
    options.UseSqlite(connectionString));

// ===== 2. Dependency Injection =====
builder.Services.AddScoped<IMovieService, MovieService>();

var app = builder.Build();

// ===== 3. Инициализация БД с тестовыми данными =====
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<MoviesContext>();
    context.Database.Migrate();
}

// ===== 4. Endpoints =====

// GET / - Приветствие
app.MapGet("/", () =>
    Results.Json(new
    {
        message = " Movie API",
        version = builder.Configuration["MovieAppSettings:Version"]
    }));

// ===== ЗАДАНИЕ 4.a: GET /api/data (все фильмы) =====
app.MapGet("/api/data", async (IMovieService movieService) =>
{
    var movies = await movieService.GetAllMoviesAsync();

    var result = movies.Select(m => new
    {
        id = m.MovieId,
        title = m.Title,
        genre = m.Genre,
        description = m.Description,
        year = m.Year,
        mainActors = m.MainActors,
        country = m.Country,
        rating = m.Rating,
        formattedRating = movieService.GetFormattedRating(m.Rating),
        displayInfo = m.DisplayInfo,
        shortDescription = m.ShortDescription,
        appInfo = movieService.GetAppInfo()
    });

    return Results.Ok(result);
})
.WithName("GetAllMovies");


// GET /api/movies - Все фильмы
app.MapGet("/api/movies", async (IMovieService movieService) =>
{
    var movies = await movieService.GetAllMoviesAsync();

    return Results.Ok(movies.Select(m => new
    {
        id = m.MovieId,
        title = m.Title,
        genre = m.Genre,
        year = m.Year,
        rating = m.Rating,
        formattedRating = movieService.GetFormattedRating(m.Rating),
        country = m.Country
    }));
})
.WithName("GetMoviesList");


// GET /api/movies/{id} - Фильм по ID
app.MapGet("/api/movies/{id}", async (int id, IMovieService movieService) =>
{
    var movie = await movieService.GetMovieByIdAsync(id);

    if (movie == null)
        return Results.NotFound(new { error = "Фильм не найден" });

    return Results.Ok(new
    {
        id = movie.MovieId,
        title = movie.Title,
        genre = movie.Genre,
        description = movie.Description,
        year = movie.Year,
        mainActors = movie.MainActors,
        country = movie.Country,
        rating = movie.Rating,
        formattedRating = movieService.GetFormattedRating(movie.Rating),
        displayInfo = movie.DisplayInfo
    });
})
.WithName("GetMovieById");


// GET /api/movies/genre/{genre} - Фильмы по жанру
app.MapGet("/api/movies/genre/{genre}", async (string genre, IMovieService movieService) =>
{
    var movies = await movieService.GetMoviesByGenreAsync(genre);

    return Results.Ok(new
    {
        genre = genre,
        count = movies.Count(),
        movies = movies.Select(m => new
        {
            id = m.MovieId,
            title = m.Title,
            year = m.Year,
            rating = m.Rating
        })
    });
})
.WithName("GetMoviesByGenre");


// GET /api/movies/top/{count} - Топ фильмов по рейтингу
app.MapGet("/api/movies/top/{count}", async (int count, IMovieService movieService) =>
{
    var movies = await movieService.GetTopRatedMoviesAsync(count);

    return Results.Ok(new
    {
        topCount = count,
        movies = movies.Select(m => new
        {
            id = m.MovieId,
            title = m.Title,
            year = m.Year,
            rating = m.Rating,
            formattedRating = movieService.GetFormattedRating(m.Rating),
            genre = m.Genre
        })
    });
})
.WithName("GetTopMovies");


// ===== ЗАДАНИЕ 2: GET /api/config - Конфигурация =====
app.MapGet("/api/config", (IConfiguration config) =>
{
    return Results.Ok(new
    {
        appName = config["MovieAppSettings:AppName"],
        version = config["MovieAppSettings:Version"],
        maxMovies = int.Parse(config["MovieAppSettings:MaxMovies"] ?? "0"),
        defaultRating = decimal.Parse(
        config["MovieAppSettings:DefaultRating"] ?? "0",
        System.Globalization.CultureInfo.InvariantCulture),
        developer = config["MovieAppSettings:Developer"],
        connectionString = config.GetConnectionString("DefaultConnection")
    });
})
.WithName("GetConfig");


// GET /api/info - Дополнительная информация
app.MapGet("/api/info", (IMovieService movieService, IConfiguration config) =>
{
    return Results.Ok(new
    {
        app = movieService.GetAppInfo(),
        version = config["MovieAppSettings:Version"],
        developer = config["MovieAppSettings:Developer"],
        maxMovies = config["MovieAppSettings:MaxMovies"],
        timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
    });
})
.WithName("GetInfo");


app.Run();