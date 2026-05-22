using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace QuizMaster.Core.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Quizzes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Title = table.Column<string>(type: "TEXT", nullable: false),
                    Description = table.Column<string>(type: "TEXT", nullable: false),
                    Category = table.Column<string>(type: "TEXT", nullable: false),
                    IsPublished = table.Column<bool>(type: "INTEGER", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Quizzes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PlayerScores",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    PlayerName = table.Column<string>(type: "TEXT", nullable: false),
                    Score = table.Column<int>(type: "INTEGER", nullable: false),
                    TimeTaken = table.Column<int>(type: "INTEGER", nullable: false),
                    CompletedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    QuizId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PlayerScores", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PlayerScores_Quizzes_QuizId",
                        column: x => x.QuizId,
                        principalTable: "Quizzes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Questions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Text = table.Column<string>(type: "TEXT", nullable: false),
                    Type = table.Column<int>(type: "INTEGER", nullable: false),
                    Points = table.Column<int>(type: "INTEGER", nullable: false),
                    Order = table.Column<int>(type: "INTEGER", nullable: false),
                    QuizId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Questions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Questions_Quizzes_QuizId",
                        column: x => x.QuizId,
                        principalTable: "Quizzes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Answers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Text = table.Column<string>(type: "TEXT", nullable: false),
                    IsCorrect = table.Column<bool>(type: "INTEGER", nullable: false),
                    Order = table.Column<int>(type: "INTEGER", nullable: false),
                    QuestionId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Answers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Answers_Questions_QuestionId",
                        column: x => x.QuestionId,
                        principalTable: "Questions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Quizzes",
                columns: new[] { "Id", "Category", "CreatedAt", "Description", "IsPublished", "Title" },
                values: new object[,]
                {
                    { 1, "General", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "A mix of everyday facts and trivia.", true, "General Knowledge" },
                    { 2, "History", new DateTime(2025, 1, 2, 0, 0, 0, 0, DateTimeKind.Utc), "Test your knowledge of major historical events.", true, "History 101" },
                    { 3, "Math", new DateTime(2025, 1, 3, 0, 0, 0, 0, DateTimeKind.Utc), "Sharpen your math skills with quick problems.", true, "Math Challenge" }
                });

            migrationBuilder.InsertData(
                table: "PlayerScores",
                columns: new[] { "Id", "CompletedAt", "PlayerName", "QuizId", "Score", "TimeTaken" },
                values: new object[,]
                {
                    { 1, new DateTime(2025, 1, 11, 0, 0, 0, 0, DateTimeKind.Utc), "Alice", 1, 30, 85 },
                    { 2, new DateTime(2025, 1, 12, 0, 0, 0, 0, DateTimeKind.Utc), "Bob", 1, 20, 95 },
                    { 3, new DateTime(2025, 1, 13, 0, 0, 0, 0, DateTimeKind.Utc), "Charlie", 2, 20, 120 },
                    { 4, new DateTime(2025, 1, 14, 0, 0, 0, 0, DateTimeKind.Utc), "Diana", 2, 30, 110 },
                    { 5, new DateTime(2025, 1, 15, 0, 0, 0, 0, DateTimeKind.Utc), "Ethan", 3, 20, 60 }
                });

            migrationBuilder.InsertData(
                table: "Questions",
                columns: new[] { "Id", "Order", "Points", "QuizId", "Text", "Type" },
                values: new object[,]
                {
                    { 1, 1, 10, 1, "What is the capital of France?", 0 },
                    { 2, 2, 10, 1, "Which planet is known as the Red Planet?", 0 },
                    { 3, 3, 10, 1, "The Pacific Ocean is the largest ocean on Earth.", 1 },
                    { 4, 1, 10, 2, "In which year did World War II end?", 0 },
                    { 5, 2, 10, 2, "Who was the first President of the United States?", 0 },
                    { 6, 3, 10, 2, "The Roman Empire fell before the Middle Ages began.", 1 },
                    { 7, 1, 10, 3, "What is 12 × 8?", 0 },
                    { 8, 2, 10, 3, "A right angle measures 90 degrees.", 1 }
                });

            migrationBuilder.InsertData(
                table: "Answers",
                columns: new[] { "Id", "IsCorrect", "Order", "QuestionId", "Text" },
                values: new object[,]
                {
                    { 1, true, 1, 1, "Paris" },
                    { 2, false, 2, 1, "Madrid" },
                    { 3, false, 3, 1, "Rome" },
                    { 4, true, 1, 2, "Mars" },
                    { 5, false, 2, 2, "Venus" },
                    { 6, false, 3, 2, "Jupiter" },
                    { 7, true, 1, 3, "True" },
                    { 8, false, 2, 3, "False" },
                    { 9, true, 1, 4, "1945" },
                    { 10, false, 2, 4, "1939" },
                    { 11, false, 3, 4, "1950" },
                    { 12, true, 1, 5, "George Washington" },
                    { 13, false, 2, 5, "Thomas Jefferson" },
                    { 14, false, 3, 5, "Abraham Lincoln" },
                    { 15, false, 1, 6, "True" },
                    { 16, true, 2, 6, "False" },
                    { 17, true, 1, 7, "96" },
                    { 18, false, 2, 7, "108" },
                    { 19, false, 3, 7, "88" },
                    { 20, true, 1, 8, "True" },
                    { 21, false, 2, 8, "False" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Answers_QuestionId",
                table: "Answers",
                column: "QuestionId");

            migrationBuilder.CreateIndex(
                name: "IX_PlayerScores_QuizId",
                table: "PlayerScores",
                column: "QuizId");

            migrationBuilder.CreateIndex(
                name: "IX_Questions_QuizId",
                table: "Questions",
                column: "QuizId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Answers");

            migrationBuilder.DropTable(
                name: "PlayerScores");

            migrationBuilder.DropTable(
                name: "Questions");

            migrationBuilder.DropTable(
                name: "Quizzes");
        }
    }
}
