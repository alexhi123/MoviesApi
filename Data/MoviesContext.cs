using Microsoft.EntityFrameworkCore;
using MoviesApi.Entities;

namespace MoviesApi.Data
{
    public class MoviesContext : DbContext
    {
        public MoviesContext(DbContextOptions<MoviesContext> options)
            : base(options) { }

        public DbSet<Movie> Movies { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Имя таблицы
            modelBuilder.Entity<Movie>().ToTable("Movies");

            // Индекс по названию
            modelBuilder.Entity<Movie>()
                .HasIndex(m => m.Title)
                .HasDatabaseName("IX_Movies_Title");

            // Значение по умолчанию для рейтинга
            modelBuilder.Entity<Movie>()
                .Property(m => m.Rating)
                .HasDefaultValue(0.0m);

            // Тестовые данные
            modelBuilder.Entity<Movie>().HasData(
                new Movie
                {
                    MovieId = 1,
                    Title = "Побег из Шоушенка",
                    Genre = "Драма",
                    Description = "Бухгалтер Энди Дюфрейн приговорён к пожизненному заключению за убийство жены и её любовника. В тюрьме он находит настоящего друга и сохраняет надежду на свободу.",
                    Year = 1994,
                    MainActors = "Тим Роббинс, Морган Фриман",
                    Country = "США",
                    Rating = 9.3m
                },
                new Movie
                {
                    MovieId = 2,
                    Title = "Крёстный отец",
                    Genre = "Криминал, Драма",
                    Description = "История итальянской мафиозной семьи Корлеоне в Америке. Майкл Корлеоне вынужден вступить в семейный бизнес и стать новым крёстным отцом.",
                    Year = 1972,
                    MainActors = "Марлон Брандо, Аль Пачино",
                    Country = "США",
                    Rating = 9.2m
                },
                new Movie
                {
                    MovieId = 3,
                    Title = "Тёмный рыцарь",
                    Genre = "Боевик, Криминал",
                    Description = "Бэтмен продолжает бороться с преступностью в Готэме. На его пути встаёт Джокер — злодей, стремящийся погрузить город в хаос.",
                    Year = 2008,
                    MainActors = "Кристиан Бэйл, Хит Леджер",
                    Country = "США, Великобритания",
                    Rating = 9.0m
                },
                new Movie
                {
                    MovieId = 4,
                    Title = "Начало",
                    Genre = "Фантастика, Боевик",
                    Description = "Профессиональный вор, специализирующийся на краже секретов из снов, получает задание внедрить идею в сознание человека.",
                    Year = 2010,
                    MainActors = "Леонардо ДиКаприо, Джозеф Гордон-Левитт",
                    Country = "США, Великобритания",
                    Rating = 8.8m
                },
                new Movie
                {
                    MovieId = 5,
                    Title = "Интерстеллар",
                    Genre = "Фантастика, Драма",
                    Description = "Команда исследователей отправляется в космическое путешествие через червоточину в поисках нового дома для человечества.",
                    Year = 2014,
                    MainActors = "Мэттью МакКонахи, Энн Хэтэуэй",
                    Country = "США, Великобритания",
                    Rating = 8.6m
                }
            );
        }
    }
}