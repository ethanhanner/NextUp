using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace API.Data.Migrations;

/// <inheritdoc />
public partial class _20261220164511_AddGamesAndRelatedEntities : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "EsrbRatings",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Abbreviation = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                IgdbId = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_EsrbRatings", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Genres",
            columns: table => new
            {
                Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                IgdbId = table.Column<int>(type: "int", nullable: false),
                Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Slug = table.Column<string>(type: "nvarchar(max)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Genres", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Platforms",
            columns: table => new
            {
                Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                IgdbId = table.Column<int>(type: "int", nullable: false),
                Abbreviation = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Slug = table.Column<string>(type: "nvarchar(max)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Platforms", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Games",
            columns: table => new
            {
                Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                IgdbId = table.Column<int>(type: "int", nullable: false),
                Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Slug = table.Column<string>(type: "nvarchar(max)", nullable: false),
                CriticScore = table.Column<double>(type: "float", nullable: false),
                CriticScoreCount = table.Column<int>(type: "int", nullable: false),
                ReleaseDate = table.Column<DateOnly>(type: "date", nullable: false),
                Summary = table.Column<string>(type: "nvarchar(max)", nullable: false),
                TimeToBeatNormally = table.Column<int>(type: "int", nullable: false),
                TimeToBeatHastily = table.Column<int>(type: "int", nullable: false),
                TimeToBeatCompletely = table.Column<int>(type: "int", nullable: false),
                CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                IgdbUpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                LastSyncedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                CoverArtId = table.Column<int>(type: "int", nullable: true),
                EsrbRatingId = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Games", x => x.Id);
                table.ForeignKey(
                    name: "FK_Games_EsrbRatings_EsrbRatingId",
                    column: x => x.EsrbRatingId,
                    principalTable: "EsrbRatings",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Games_Images_CoverArtId",
                    column: x => x.CoverArtId,
                    principalTable: "Images",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.SetNull);
            });

        migrationBuilder.CreateTable(
            name: "BacklogEntries",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Status = table.Column<int>(type: "int", nullable: false),
                TimePlayed = table.Column<int>(type: "int", nullable: false),
                DateAdded = table.Column<DateOnly>(type: "date", nullable: false),
                DateStarted = table.Column<DateOnly>(type: "date", nullable: true),
                DateCompleted = table.Column<DateOnly>(type: "date", nullable: true),
                DateDropped = table.Column<DateOnly>(type: "date", nullable: true),
                UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                GameId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                PlatformId = table.Column<string>(type: "nvarchar(450)", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_BacklogEntries", x => x.Id);
                table.ForeignKey(
                    name: "FK_BacklogEntries_AspNetUsers_UserId",
                    column: x => x.UserId,
                    principalTable: "AspNetUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_BacklogEntries_Games_GameId",
                    column: x => x.GameId,
                    principalTable: "Games",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_BacklogEntries_Platforms_PlatformId",
                    column: x => x.PlatformId,
                    principalTable: "Platforms",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.SetNull);
            });

        migrationBuilder.CreateTable(
            name: "GameGenre",
            columns: table => new
            {
                GameId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                GenresId = table.Column<string>(type: "nvarchar(450)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_GameGenre", x => new { x.GameId, x.GenresId });
                table.ForeignKey(
                    name: "FK_GameGenre_Games_GameId",
                    column: x => x.GameId,
                    principalTable: "Games",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_GameGenre_Genres_GenresId",
                    column: x => x.GenresId,
                    principalTable: "Genres",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "GamePlatform",
            columns: table => new
            {
                GameId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                PlatformsId = table.Column<string>(type: "nvarchar(450)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_GamePlatform", x => new { x.GameId, x.PlatformsId });
                table.ForeignKey(
                    name: "FK_GamePlatform_Games_GameId",
                    column: x => x.GameId,
                    principalTable: "Games",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_GamePlatform_Platforms_PlatformsId",
                    column: x => x.PlatformsId,
                    principalTable: "Platforms",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_BacklogEntries_GameId",
            table: "BacklogEntries",
            column: "GameId");

        migrationBuilder.CreateIndex(
            name: "IX_BacklogEntries_PlatformId",
            table: "BacklogEntries",
            column: "PlatformId");

        migrationBuilder.CreateIndex(
            name: "IX_BacklogEntries_UserId",
            table: "BacklogEntries",
            column: "UserId");

        migrationBuilder.CreateIndex(
            name: "IX_EsrbRatings_IgdbId",
            table: "EsrbRatings",
            column: "IgdbId",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_GameGenre_GenresId",
            table: "GameGenre",
            column: "GenresId");

        migrationBuilder.CreateIndex(
            name: "IX_GamePlatform_PlatformsId",
            table: "GamePlatform",
            column: "PlatformsId");

        migrationBuilder.CreateIndex(
            name: "IX_Games_CoverArtId",
            table: "Games",
            column: "CoverArtId",
            unique: true,
            filter: "[CoverArtId] IS NOT NULL");

        migrationBuilder.CreateIndex(
            name: "IX_Games_EsrbRatingId",
            table: "Games",
            column: "EsrbRatingId");

        migrationBuilder.CreateIndex(
            name: "IX_Games_IgdbId",
            table: "Games",
            column: "IgdbId",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Genres_IgdbId",
            table: "Genres",
            column: "IgdbId",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Platforms_IgdbId",
            table: "Platforms",
            column: "IgdbId",
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "BacklogEntries");

        migrationBuilder.DropTable(
            name: "GameGenre");

        migrationBuilder.DropTable(
            name: "GamePlatform");

        migrationBuilder.DropTable(
            name: "Genres");

        migrationBuilder.DropTable(
            name: "Games");

        migrationBuilder.DropTable(
            name: "Platforms");

        migrationBuilder.DropTable(
            name: "EsrbRatings");
    }
}
