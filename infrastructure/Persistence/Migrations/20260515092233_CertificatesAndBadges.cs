using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Persistence.Migrations
{
    /// <inheritdoc />
    public partial class CertificatesAndBadges : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Certificates_VolunteeringOpportunities_OpportunityId",
                table: "Certificates");

            migrationBuilder.AlterColumn<int>(
                name: "OpportunityId",
                table: "Certificates",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddForeignKey(
                name: "FK_Certificates_VolunteeringOpportunities_OpportunityId",
                table: "Certificates",
                column: "OpportunityId",
                principalTable: "VolunteeringOpportunities",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Certificates_VolunteeringOpportunities_OpportunityId",
                table: "Certificates");

            migrationBuilder.AlterColumn<int>(
                name: "OpportunityId",
                table: "Certificates",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Certificates_VolunteeringOpportunities_OpportunityId",
                table: "Certificates",
                column: "OpportunityId",
                principalTable: "VolunteeringOpportunities",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
