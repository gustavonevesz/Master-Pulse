using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MasterPulse.Infrastructure.Persistence.Migrations
{
    public partial class AddPatientDisplayName : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "PatientDisplayName",
                table: "SurveyResponses",
                type: "TEXT",
                maxLength: 200,
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PatientDisplayName",
                table: "SurveyResponses");
        }
    }
}
