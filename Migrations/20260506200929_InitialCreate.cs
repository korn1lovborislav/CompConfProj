using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ComputerConfigurator.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Cases",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    FormFactor = table.Column<string>(type: "TEXT", nullable: false),
                    Price = table.Column<decimal>(type: "TEXT", nullable: false),
                    ConfigurationId = table.Column<int>(type: "INTEGER", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Cases", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Configurations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    CPUId = table.Column<int>(type: "INTEGER", nullable: true),
                    MotherboardId = table.Column<int>(type: "INTEGER", nullable: true),
                    GPUId = table.Column<int>(type: "INTEGER", nullable: true),
                    RAMId = table.Column<int>(type: "INTEGER", nullable: true),
                    StorageId = table.Column<int>(type: "INTEGER", nullable: true),
                    PowerSupplyId = table.Column<int>(type: "INTEGER", nullable: true),
                    CaseId = table.Column<int>(type: "INTEGER", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Configurations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Configurations_Cases_CaseId",
                        column: x => x.CaseId,
                        principalTable: "Cases",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "CPUs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    Socket = table.Column<string>(type: "TEXT", nullable: false),
                    Cores = table.Column<int>(type: "INTEGER", nullable: false),
                    Price = table.Column<decimal>(type: "TEXT", nullable: false),
                    ConfigurationId = table.Column<int>(type: "INTEGER", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CPUs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CPUs_Configurations_ConfigurationId",
                        column: x => x.ConfigurationId,
                        principalTable: "Configurations",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "GPUs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    VRAM = table.Column<int>(type: "INTEGER", nullable: false),
                    Price = table.Column<decimal>(type: "TEXT", nullable: false),
                    ConfigurationId = table.Column<int>(type: "INTEGER", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GPUs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_GPUs_Configurations_ConfigurationId",
                        column: x => x.ConfigurationId,
                        principalTable: "Configurations",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Motherboards",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    Socket = table.Column<string>(type: "TEXT", nullable: false),
                    FormFactor = table.Column<string>(type: "TEXT", nullable: false),
                    Price = table.Column<decimal>(type: "TEXT", nullable: false),
                    ConfigurationId = table.Column<int>(type: "INTEGER", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Motherboards", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Motherboards_Configurations_ConfigurationId",
                        column: x => x.ConfigurationId,
                        principalTable: "Configurations",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "PowerSupplies",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    Wattage = table.Column<int>(type: "INTEGER", nullable: false),
                    Efficiency = table.Column<string>(type: "TEXT", nullable: false),
                    Price = table.Column<decimal>(type: "TEXT", nullable: false),
                    ConfigurationId = table.Column<int>(type: "INTEGER", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PowerSupplies", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PowerSupplies_Configurations_ConfigurationId",
                        column: x => x.ConfigurationId,
                        principalTable: "Configurations",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "RAMs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    Capacity = table.Column<int>(type: "INTEGER", nullable: false),
                    Type = table.Column<string>(type: "TEXT", nullable: false),
                    Price = table.Column<decimal>(type: "TEXT", nullable: false),
                    ConfigurationId = table.Column<int>(type: "INTEGER", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RAMs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RAMs_Configurations_ConfigurationId",
                        column: x => x.ConfigurationId,
                        principalTable: "Configurations",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Storages",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    Capacity = table.Column<int>(type: "INTEGER", nullable: false),
                    Type = table.Column<string>(type: "TEXT", nullable: false),
                    Price = table.Column<decimal>(type: "TEXT", nullable: false),
                    ConfigurationId = table.Column<int>(type: "INTEGER", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Storages", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Storages_Configurations_ConfigurationId",
                        column: x => x.ConfigurationId,
                        principalTable: "Configurations",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_Cases_ConfigurationId",
                table: "Cases",
                column: "ConfigurationId");

            migrationBuilder.CreateIndex(
                name: "IX_Configurations_CaseId",
                table: "Configurations",
                column: "CaseId");

            migrationBuilder.CreateIndex(
                name: "IX_Configurations_CPUId",
                table: "Configurations",
                column: "CPUId");

            migrationBuilder.CreateIndex(
                name: "IX_Configurations_GPUId",
                table: "Configurations",
                column: "GPUId");

            migrationBuilder.CreateIndex(
                name: "IX_Configurations_MotherboardId",
                table: "Configurations",
                column: "MotherboardId");

            migrationBuilder.CreateIndex(
                name: "IX_Configurations_PowerSupplyId",
                table: "Configurations",
                column: "PowerSupplyId");

            migrationBuilder.CreateIndex(
                name: "IX_Configurations_RAMId",
                table: "Configurations",
                column: "RAMId");

            migrationBuilder.CreateIndex(
                name: "IX_Configurations_StorageId",
                table: "Configurations",
                column: "StorageId");

            migrationBuilder.CreateIndex(
                name: "IX_CPUs_ConfigurationId",
                table: "CPUs",
                column: "ConfigurationId");

            migrationBuilder.CreateIndex(
                name: "IX_GPUs_ConfigurationId",
                table: "GPUs",
                column: "ConfigurationId");

            migrationBuilder.CreateIndex(
                name: "IX_Motherboards_ConfigurationId",
                table: "Motherboards",
                column: "ConfigurationId");

            migrationBuilder.CreateIndex(
                name: "IX_PowerSupplies_ConfigurationId",
                table: "PowerSupplies",
                column: "ConfigurationId");

            migrationBuilder.CreateIndex(
                name: "IX_RAMs_ConfigurationId",
                table: "RAMs",
                column: "ConfigurationId");

            migrationBuilder.CreateIndex(
                name: "IX_Storages_ConfigurationId",
                table: "Storages",
                column: "ConfigurationId");

            migrationBuilder.AddForeignKey(
                name: "FK_Cases_Configurations_ConfigurationId",
                table: "Cases",
                column: "ConfigurationId",
                principalTable: "Configurations",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Configurations_CPUs_CPUId",
                table: "Configurations",
                column: "CPUId",
                principalTable: "CPUs",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Configurations_GPUs_GPUId",
                table: "Configurations",
                column: "GPUId",
                principalTable: "GPUs",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Configurations_Motherboards_MotherboardId",
                table: "Configurations",
                column: "MotherboardId",
                principalTable: "Motherboards",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Configurations_PowerSupplies_PowerSupplyId",
                table: "Configurations",
                column: "PowerSupplyId",
                principalTable: "PowerSupplies",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Configurations_RAMs_RAMId",
                table: "Configurations",
                column: "RAMId",
                principalTable: "RAMs",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Configurations_Storages_StorageId",
                table: "Configurations",
                column: "StorageId",
                principalTable: "Storages",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Cases_Configurations_ConfigurationId",
                table: "Cases");

            migrationBuilder.DropForeignKey(
                name: "FK_CPUs_Configurations_ConfigurationId",
                table: "CPUs");

            migrationBuilder.DropForeignKey(
                name: "FK_GPUs_Configurations_ConfigurationId",
                table: "GPUs");

            migrationBuilder.DropForeignKey(
                name: "FK_Motherboards_Configurations_ConfigurationId",
                table: "Motherboards");

            migrationBuilder.DropForeignKey(
                name: "FK_PowerSupplies_Configurations_ConfigurationId",
                table: "PowerSupplies");

            migrationBuilder.DropForeignKey(
                name: "FK_RAMs_Configurations_ConfigurationId",
                table: "RAMs");

            migrationBuilder.DropForeignKey(
                name: "FK_Storages_Configurations_ConfigurationId",
                table: "Storages");

            migrationBuilder.DropTable(
                name: "Configurations");

            migrationBuilder.DropTable(
                name: "CPUs");

            migrationBuilder.DropTable(
                name: "Cases");

            migrationBuilder.DropTable(
                name: "GPUs");

            migrationBuilder.DropTable(
                name: "Motherboards");

            migrationBuilder.DropTable(
                name: "PowerSupplies");

            migrationBuilder.DropTable(
                name: "RAMs");

            migrationBuilder.DropTable(
                name: "Storages");
        }
    }
}
