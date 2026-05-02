using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MoviesApi.Migrations
{
    /// <inheritdoc />
    public partial class MovieApi : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Movies",
                columns: table => new
                {
                    MovieId = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Title = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                    Genre = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "TEXT", maxLength: 1000, nullable: false),
                    Year = table.Column<int>(type: "INTEGER", nullable: false),
                    MainActors = table.Column<string>(type: "TEXT", maxLength: 500, nullable: false),
                    Country = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Rating = table.Column<decimal>(type: "decimal(5,1)", nullable: false, defaultValue: 0.0m)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Movies", x => x.MovieId);
                });

            migrationBuilder.InsertData(
                table: "Movies",
                columns: new[] { "MovieId", "Country", "Description", "Genre", "MainActors", "Rating", "Title", "Year" },
                values: new object[,]
                {
                    { 1, "США", "Бухгалтер Энди Дюфрейн приговорён к пожизненному заключению за убийство жены и её любовника. В тюрьме он находит настоящего друга и сохраняет надежду на свободу.", "Драма", "Тим Роббинс, Морган Фриман", 9.3m, "Побег из Шоушенка", 1994 },
                    { 2, "США", "История итальянской мафиозной семьи Корлеоне в Америке. Майкл Корлеоне вынужден вступить в семейный бизнес и стать новым крёстным отцом.", "Криминал, Драма", "Марлон Брандо, Аль Пачино", 9.2m, "Крёстный отец", 1972 },
                    { 3, "США, Великобритания", "Бэтмен продолжает бороться с преступностью в Готэме. На его пути встаёт Джокер — злодей, стремящийся погрузить город в хаос.", "Боевик, Криминал", "Кристиан Бэйл, Хит Леджер", 9.0m, "Тёмный рыцарь", 2008 },
                    { 4, "США, Великобритания", "Профессиональный вор, специализирующийся на краже секретов из снов, получает задание внедрить идею в сознание человека.", "Фантастика, Боевик", "Леонардо ДиКаприо, Джозеф Гордон-Левитт", 8.8m, "Начало", 2010 },
                    { 5, "США, Великобритания", "Команда исследователей отправляется в космическое путешествие через червоточину в поисках нового дома для человечества.", "Фантастика, Драма", "Мэттью МакКонахи, Энн Хэтэуэй", 8.6m, "Интерстеллар", 2014 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Movies_Title",
                table: "Movies",
                column: "Title");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Movies");
        }
    }
}
