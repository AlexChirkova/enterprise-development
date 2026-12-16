using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace AutoService.Infrastructure.MsSqlServer.Migrations;

/// <inheritdoc />
public partial class InitialCreate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Clients",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                FullName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                Phone = table.Column<string>(type: "nvarchar(12)", maxLength: 12, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Clients", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Mechanics",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                PassportNumber = table.Column<string>(type: "nvarchar(11)", maxLength: 11, nullable: false),
                FullName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                Specialization = table.Column<int>(type: "int", nullable: false),
                ExperienceYears = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Mechanics", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "WorkTypes",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                Category = table.Column<int>(type: "int", nullable: false),
                Cost = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                DurationMinutes = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_WorkTypes", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Cars",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                LicensePlate = table.Column<string>(type: "nvarchar(12)", maxLength: 12, nullable: false),
                Brand = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                Model = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                Year = table.Column<int>(type: "int", nullable: false),
                OwnerId = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Cars", x => x.Id);
                table.ForeignKey(
                    name: "FK_Cars_Clients_OwnerId",
                    column: x => x.OwnerId,
                    principalTable: "Clients",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "Orders",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                CarId = table.Column<int>(type: "int", nullable: false),
                ClientId = table.Column<int>(type: "int", nullable: false),
                MechanicId = table.Column<int>(type: "int", nullable: false),
                ReceivedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                IssuedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Orders", x => x.Id);
                table.ForeignKey(
                    name: "FK_Orders_Cars_CarId",
                    column: x => x.CarId,
                    principalTable: "Cars",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Orders_Clients_ClientId",
                    column: x => x.ClientId,
                    principalTable: "Clients",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Orders_Mechanics_MechanicId",
                    column: x => x.MechanicId,
                    principalTable: "Mechanics",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "OrderWorkTypes",
            columns: table => new
            {
                OrderId = table.Column<int>(type: "int", nullable: false),
                WorkTypeId = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_OrderWorkTypes", x => new { x.OrderId, x.WorkTypeId });
                table.ForeignKey(
                    name: "FK_OrderWorkTypes_Orders_OrderId",
                    column: x => x.OrderId,
                    principalTable: "Orders",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_OrderWorkTypes_WorkTypes_WorkTypeId",
                    column: x => x.WorkTypeId,
                    principalTable: "WorkTypes",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.InsertData(
            table: "Clients",
            columns: ["Id", "FullName", "Phone"],
            values: new object[,]
            {
                { 1, "Морозова Ирина Павловна", "+79171234501" },
                { 2, "Борисов Денис Олегович", "+79272345602" },
                { 3, "Воронцов Глеб Андреевич", "+79373456703" },
                { 4, "Гаврилова Нина Сергеевна", "+79174567804" },
                { 5, "Яшин Тимур Ильич", "+79275678905" },
                { 6, "Ефимова Вера Николаевна", "+79376789006" },
                { 7, "Жданов Роман Петрович", "+79177890107" },
                { 8, "Абрамова Дарья Михайловна", "+79278901208" },
                { 9, "Исаев Марк Артёмович", "+79379012309" },
                { 10, "Карпова Алина Евгеньевна", "+79170123410" }
            });

        migrationBuilder.InsertData(
            table: "Mechanics",
            columns: ["Id", "ExperienceYears", "FullName", "PassportNumber", "Specialization"],
            values: new object[,]
            {
                { 1, 14, "Сергеев Олег Викторович", "3612 458301", 1 },
                { 2, 6, "Тимофеев Артур Ильич", "3615 902117", 1 },
                { 3, 9, "Гусев Николай Петрович", "3609 334820", 3 },
                { 4, 3, "Жуков Евгений Андреевич", "3618 771045", 3 },
                { 5, 11, "Захаров Виталий Романович", "3611 208936", 2 },
                { 6, 2, "Ершов Кирилл Денисович", "3620 563712", 2 },
                { 7, 8, "Медведев Степан Олегович", "3614 117594", 4 },
                { 8, 5, "Комаров Илья Сергеевич", "3616 840263", 4 },
                { 9, 12, "Белов Антон Юрьевич", "3610 692478", 5 },
                { 10, 4, "Титов Глеб Максимович", "3619 425081", 6 }
            });

        migrationBuilder.InsertData(
            table: "WorkTypes",
            columns: ["Id", "Category", "Cost", "DurationMinutes", "Name"],
            values: new object[,]
            {
                { 1, 1, 1500m, 40, "Замена масла в двигателе" },
                { 2, 1, 7500m, 180, "Замена ремня ГРМ" },
                { 3, 2, 2800m, 60, "Замена масла в коробке передач" },
                { 4, 2, 12000m, 240, "Замена сцепления" },
                { 5, 3, 6400m, 150, "Замена амортизаторов" },
                { 6, 3, 4200m, 120, "Замена сайлентблоков" },
                { 7, 4, 900m, 20, "Замена аккумулятора" },
                { 8, 4, 3600m, 90, "Ремонт стартера" },
                { 9, 5, 9000m, 300, "Покраска бампера" },
                { 10, 6, 1800m, 45, "Компьютерная диагностика" },
                { 11, 3, 2500m, 60, "Развал-схождение" },
                { 12, 4, 4100m, 120, "Ремонт генератора" }
            });

        migrationBuilder.InsertData(
            table: "Cars",
            columns: ["Id", "Brand", "LicensePlate", "Model", "OwnerId", "Year"],
            values: new object[,]
            {
                { 1, "Lada", "А123ВС163", "Vesta", 1, 2019 },
                { 2, "Kia", "В456ЕК163", "Rio", 2, 2017 },
                { 3, "Toyota", "Е789МН163", "Camry", 3, 2021 },
                { 4, "Hyundai", "К321ОР163", "Creta", 4, 2020 },
                { 5, "Renault", "М654РС163", "Duster", 5, 2016 },
                { 6, "Skoda", "Н987СТ163", "Rapid", 6, 2018 },
                { 7, "Volkswagen", "О147ТУ163", "Tiguan", 7, 2022 },
                { 8, "Nissan", "Р258УХ163", "X-Trail", 8, 2015 },
                { 9, "Mazda", "С369ХА163", "CX-5", 9, 2019 },
                { 10, "Chery", "Т741АВ163", "Tiggo 7 Pro", 10, 2023 },
                { 11, "Lada", "У852ВЕ163", "Largus", 1, 2014 },
                { 12, "Geely", "Х963ЕК163", "Coolray", 2, 2024 },
                { 13, "BMW", "А159МО163", "X3", 3, 2017 }
            });

        migrationBuilder.InsertData(
            table: "Orders",
            columns: ["Id", "CarId", "ClientId", "IssuedAt", "MechanicId", "ReceivedAt"],
            values: new object[,]
            {
                { 1, 1, 1, new DateTime(2026, 9, 2, 16, 0, 0, 0, DateTimeKind.Utc), 1, new DateTime(2026, 9, 2, 10, 0, 0, 0, DateTimeKind.Utc) },
                { 2, 3, 3, new DateTime(2026, 8, 14, 12, 0, 0, 0, DateTimeKind.Utc), 10, new DateTime(2026, 8, 14, 9, 30, 0, 0, DateTimeKind.Utc) },
                { 3, 4, 4, new DateTime(2026, 10, 6, 15, 0, 0, 0, DateTimeKind.Utc), 2, new DateTime(2026, 10, 6, 11, 0, 0, 0, DateTimeKind.Utc) },
                { 4, 8, 8, new DateTime(2026, 10, 21, 18, 0, 0, 0, DateTimeKind.Utc), 7, new DateTime(2026, 10, 20, 9, 0, 0, 0, DateTimeKind.Utc) },
                { 5, 11, 1, new DateTime(2026, 9, 26, 17, 0, 0, 0, DateTimeKind.Utc), 3, new DateTime(2026, 9, 25, 13, 0, 0, 0, DateTimeKind.Utc) },
                { 6, 6, 6, new DateTime(2026, 9, 19, 18, 0, 0, 0, DateTimeKind.Utc), 1, new DateTime(2026, 9, 18, 15, 0, 0, 0, DateTimeKind.Utc) },
                { 7, 2, 2, new DateTime(2026, 11, 4, 12, 0, 0, 0, DateTimeKind.Utc), 3, new DateTime(2026, 11, 3, 10, 0, 0, 0, DateTimeKind.Utc) },
                { 8, 5, 5, new DateTime(2026, 11, 5, 16, 0, 0, 0, DateTimeKind.Utc), 3, new DateTime(2026, 11, 5, 12, 0, 0, 0, DateTimeKind.Utc) },
                { 9, 1, 1, new DateTime(2026, 11, 10, 11, 0, 0, 0, DateTimeKind.Utc), 10, new DateTime(2026, 11, 10, 9, 0, 0, 0, DateTimeKind.Utc) },
                { 10, 8, 8, new DateTime(2026, 11, 13, 15, 0, 0, 0, DateTimeKind.Utc), 8, new DateTime(2026, 11, 12, 14, 0, 0, 0, DateTimeKind.Utc) },
                { 11, 6, 6, new DateTime(2026, 11, 1, 10, 0, 0, 0, DateTimeKind.Utc), 4, new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                { 12, 13, 3, new DateTime(2026, 11, 14, 13, 0, 0, 0, DateTimeKind.Utc), 10, new DateTime(2026, 11, 14, 11, 0, 0, 0, DateTimeKind.Utc) },
                { 13, 8, 8, new DateTime(2026, 11, 18, 14, 0, 0, 0, DateTimeKind.Utc), 1, new DateTime(2026, 11, 18, 10, 0, 0, 0, DateTimeKind.Utc) },
                { 14, 8, 8, null, 3, new DateTime(2026, 11, 25, 16, 0, 0, 0, DateTimeKind.Utc) },
                { 15, 12, 2, new DateTime(2026, 11, 20, 13, 0, 0, 0, DateTimeKind.Utc), 3, new DateTime(2026, 11, 20, 9, 0, 0, 0, DateTimeKind.Utc) },
                { 16, 11, 1, null, 1, new DateTime(2026, 11, 27, 10, 0, 0, 0, DateTimeKind.Utc) },
                { 17, 7, 7, new DateTime(2026, 10, 30, 18, 0, 0, 0, DateTimeKind.Utc), 9, new DateTime(2026, 10, 28, 12, 0, 0, 0, DateTimeKind.Utc) },
                { 18, 9, 9, new DateTime(2026, 10, 13, 17, 0, 0, 0, DateTimeKind.Utc), 5, new DateTime(2026, 10, 11, 8, 0, 0, 0, DateTimeKind.Utc) },
                { 19, 10, 10, new DateTime(2026, 11, 21, 18, 0, 0, 0, DateTimeKind.Utc), 7, new DateTime(2026, 11, 21, 17, 0, 0, 0, DateTimeKind.Utc) },
                { 20, 4, 4, null, 10, new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Utc) }
            });

        migrationBuilder.InsertData(
            table: "OrderWorkTypes",
            columns: ["OrderId", "WorkTypeId"],
            values: new object[,]
            {
                { 1, 1 },
                { 2, 10 },
                { 3, 1 },
                { 4, 7 },
                { 4, 8 },
                { 5, 5 },
                { 5, 11 },
                { 6, 1 },
                { 6, 2 },
                { 7, 6 },
                { 7, 11 },
                { 8, 11 },
                { 9, 10 },
                { 10, 7 },
                { 10, 12 },
                { 11, 11 },
                { 12, 10 },
                { 13, 1 },
                { 14, 6 },
                { 14, 11 },
                { 15, 11 },
                { 16, 1 },
                { 17, 9 },
                { 18, 3 },
                { 18, 4 },
                { 19, 7 },
                { 20, 10 }
            });

        migrationBuilder.CreateIndex(
            name: "IX_Cars_LicensePlate",
            table: "Cars",
            column: "LicensePlate",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Cars_OwnerId",
            table: "Cars",
            column: "OwnerId");

        migrationBuilder.CreateIndex(
            name: "IX_Mechanics_PassportNumber",
            table: "Mechanics",
            column: "PassportNumber",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Orders_CarId",
            table: "Orders",
            column: "CarId");

        migrationBuilder.CreateIndex(
            name: "IX_Orders_ClientId",
            table: "Orders",
            column: "ClientId");

        migrationBuilder.CreateIndex(
            name: "IX_Orders_MechanicId",
            table: "Orders",
            column: "MechanicId");

        migrationBuilder.CreateIndex(
            name: "IX_OrderWorkTypes_WorkTypeId",
            table: "OrderWorkTypes",
            column: "WorkTypeId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "OrderWorkTypes");

        migrationBuilder.DropTable(
            name: "Orders");

        migrationBuilder.DropTable(
            name: "WorkTypes");

        migrationBuilder.DropTable(
            name: "Cars");

        migrationBuilder.DropTable(
            name: "Mechanics");

        migrationBuilder.DropTable(
            name: "Clients");
    }
}
