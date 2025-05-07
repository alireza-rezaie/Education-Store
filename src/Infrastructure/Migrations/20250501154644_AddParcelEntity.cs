using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddParcelEntity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Parcel",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Uniquecode = table.Column<string>(type: "nvarchar(24)", maxLength: 24, nullable: true),
                    StateSourceCode = table.Column<int>(type: "int", nullable: false),
                    CitySourceCode = table.Column<int>(type: "int", nullable: false),
                    StateDestCode = table.Column<int>(type: "int", nullable: false),
                    CityDestCode = table.Column<int>(type: "int", nullable: false),
                    DestCode = table.Column<int>(type: "int", nullable: false),
                    BoxSize = table.Column<int>(type: "int", nullable: false),
                    ParcelPrice = table.Column<int>(type: "int", nullable: false),
                    TotalPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    PostPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    PostFare = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    InsurancePrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Tax = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    SendplacePrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    SmsPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    NonstandardPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    BoxPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    SeviceType = table.Column<int>(type: "int", nullable: false),
                    ParcelContent = table.Column<int>(type: "int", nullable: false),
                    Senders_SenderFirstName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Senders_SenderLastName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Senders_SenderMobileNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Senders_SenderNationalCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Senders_SenderAddress = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Senders_SenderPostalCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Senders_SenderHouseNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Senders_SenderHomeUnit = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Senders_SenderDescription = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Receivers_ReceiverFirstName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Receivers_ReceiverLastName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Receivers_ReceiverMobileNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Receivers_ReceiverNationalCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Receivers_ReceiverAddress = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Receivers_ReceiverPostalCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Receivers_ReceiverHouseNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Receivers_ReceiverHomeUnit = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PictureUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsDelete = table.Column<bool>(type: "bit", nullable: false),
                    Summary = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    lastModified = table.Column<DateTime>(type: "datetime2", nullable: true),
                    lastModifiedBy = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Parcel", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Parcel_Users_lastModifiedBy",
                        column: x => x.lastModifiedBy,
                        principalTable: "Users",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_Parcel_lastModifiedBy",
                table: "Parcel",
                column: "lastModifiedBy");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Parcel");
        }
    }
}
