using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MasterPulse.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "SurveyResponses",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    SourceHash = table.Column<string>(type: "TEXT", maxLength: 64, nullable: false),
                    RespondedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    NurseName = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                    ProfessionalName = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                    NursingScore = table.Column<int>(type: "INTEGER", nullable: false),
                    MedicalScore = table.Column<int>(type: "INTEGER", nullable: false),
                    OriginalComment = table.Column<string>(type: "TEXT", maxLength: 280, nullable: true),
                    NormalizedComment = table.Column<string>(type: "TEXT", maxLength: 280, nullable: true),
                    CommentDecision = table.Column<string>(type: "TEXT", maxLength: 64, nullable: false),
                    DecisionReason = table.Column<string>(type: "TEXT", maxLength: 100, nullable: true),
                    ImportedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SurveyResponses", x => x.Id);
                    table.CheckConstraint("CK_SurveyResponses_MedicalScore", "MedicalScore BETWEEN 0 AND 10");
                    table.CheckConstraint("CK_SurveyResponses_NursingScore", "NursingScore BETWEEN 0 AND 10");
                });

            migrationBuilder.CreateIndex(
                name: "IX_SurveyResponses_SourceHash",
                table: "SurveyResponses",
                column: "SourceHash",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SurveyResponses");
        }
    }
}
