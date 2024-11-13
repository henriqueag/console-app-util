using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ConsoleAppUtil.FilterOnNestedObject.Database.Migrations
{
    /// <inheritdoc />
    public partial class Initial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Customers",
                columns: table => new
                {
                    CustomerId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FirstName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LastName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Phone = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Street = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    City = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    State = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ZipCode = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Customers", x => x.CustomerId);
                });

            migrationBuilder.CreateTable(
                name: "Orders",
                columns: table => new
                {
                    OrderId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CustomerId = table.Column<int>(type: "int", nullable: false),
                    OrderStatus = table.Column<int>(type: "int", nullable: false),
                    OrderDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    RequiredDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ShippedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    StoreId = table.Column<int>(type: "int", nullable: false),
                    StaffId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Orders", x => x.OrderId);
                    table.ForeignKey(
                        name: "FK_Orders_Customers_CustomerId",
                        column: x => x.CustomerId,
                        principalTable: "Customers",
                        principalColumn: "CustomerId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "OrderItems",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrderId = table.Column<int>(type: "int", nullable: false),
                    ItemId = table.Column<int>(type: "int", nullable: false),
                    ProductId = table.Column<int>(type: "int", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    ListPrice = table.Column<double>(type: "float", nullable: false),
                    Discount = table.Column<double>(type: "float", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrderItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OrderItems_Orders_OrderId",
                        column: x => x.OrderId,
                        principalTable: "Orders",
                        principalColumn: "OrderId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Customers",
                columns: new[] { "CustomerId", "City", "Email", "FirstName", "LastName", "Phone", "State", "Street", "ZipCode" },
                values: new object[,]
                {
                    { 5, "Sacramento", "charolette.rice@msn.com", "Charolette", "Rice", "(916) 381-6003", "CA", "107 River Dr. ", "95820" },
                    { 7, "Buffalo", "latasha.hays@hotmail.com", "Latasha", "Hays", "(716) 986-3359", "NY", "7014 Manor Station Rd. ", "14215" },
                    { 12, "Hempstead", "robby.sykes@hotmail.com", "Robby", "Sykes", "(516) 583-7761", "NY", "486 Rock Maple Street ", "11550" },
                    { 16, "New York", "emmitt.sanchez@hotmail.com", "Emmitt", "Sanchez", "(212) 945-8823", "NY", "461 Squaw Creek Road ", "10002" },
                    { 26, "Long Beach", "theo.reese@gmail.com", "Theo", "Reese", "(562) 215-2907", "NY", "8755 W. Wild Horse St. ", "11561" },
                    { 31, "Oakland", "williemae.holloway@msn.com", "Williemae", "Holloway", "(510) 246-8375", "CA", "69 Cypress St. ", "94603" },
                    { 39, "Lancaster", "janetta.aguirre@aol.com", "Janetta", "Aguirre", "(717) 670-2634", "NY", "214 Second Court ", "14086" },
                    { 43, "Houston", "mozelle.carter@aol.com", "Mozelle", "Carter", "(281) 489-9656", "TX", "895 Chestnut Ave. ", "77016" },
                    { 56, "Houston", "lolita.mosley@hotmail.com", "Lolita", "Mosley", "(281) 363-3309", "TX", "376 S. High Ridge St. ", "77016" },
                    { 67, "Sacramento", "tommie.melton@gmail.com", "Tommie", "Melton", "(916) 802-2952", "CA", "8 West Old York St. ", "95820" },
                    { 80, "Buffalo", "sarai.mckee@msn.com", "Sarai", "Mckee", "(716) 912-8110", "NY", "641 Glenwood Avenue ", "14215" },
                    { 91, "San Diego", "marvin.mullins@aol.com", "Marvin", "Mullins", "(619) 635-2027", "CA", "7489 Redwood Drive ", "92111" },
                    { 93, "Troy", "corrina.sawyer@yahoo.com", "Corrina", "Sawyer", "(248) 370-1364", "NY", "95 Briarwood Lane ", "12180" },
                    { 109, "San Jose", "monica.sears@aol.com", "Monica", "Sears", "(408) 704-8863", "CA", "57 Glenholme St. ", "95127" },
                    { 110, "Anaheim", "ollie.zimmerman@yahoo.com", "Ollie", "Zimmerman", "(657) 648-2863", "CA", "69 Wood Rd. ", "92806" },
                    { 120, "Fresno", "luz.house@gmail.com", "Luz", "House", "(559) 114-2580", "CA", "491 Railroad Street ", "93706" },
                    { 123, "Corpus Christi", "robena.hill@hotmail.com", "Robena", "Hill", "(361) 598-4414", "TX", "263 Cross St. ", "78418" },
                    { 130, "Troy", "wes.stanton@msn.com", "Wes", "Stanton", "(248) 247-5074", "NY", "8662 Tunnel Street ", "12180" },
                    { 134, "Hempstead", "brianna.moss@msn.com", "Brianna", "Moss", "(516) 156-8031", "NY", "4 Longfellow St. ", "11550" },
                    { 135, "Houston", "dorthey.jackson@msn.com", "Dorthey", "Jackson", "(281) 926-8010", "TX", "9768 Brookside St. ", "77016" }
                });

            migrationBuilder.InsertData(
                table: "Orders",
                columns: new[] { "OrderId", "CustomerId", "OrderDate", "OrderStatus", "RequiredDate", "ShippedDate", "StaffId", "StoreId" },
                values: new object[,]
                {
                    { 12, 91, new DateTime(2016, 1, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, new DateTime(2016, 1, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2016, 1, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 1 },
                    { 34, 80, new DateTime(2016, 1, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, new DateTime(2016, 1, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2016, 1, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), 6, 2 },
                    { 104, 7, new DateTime(2016, 3, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, new DateTime(2016, 3, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2016, 3, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), 7, 2 },
                    { 108, 12, new DateTime(2016, 3, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, new DateTime(2016, 3, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2016, 3, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 6, 2 },
                    { 157, 43, new DateTime(2016, 4, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, new DateTime(2016, 4, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2016, 4, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), 8, 3 },
                    { 162, 31, new DateTime(2016, 4, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, new DateTime(2016, 4, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2016, 4, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, 1 },
                    { 184, 134, new DateTime(2016, 4, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, new DateTime(2016, 4, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2016, 4, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 7, 2 },
                    { 256, 26, new DateTime(2016, 6, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, new DateTime(2016, 6, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2016, 6, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 7, 2 },
                    { 264, 5, new DateTime(2016, 6, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, new DateTime(2016, 6, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, 1 },
                    { 350, 31, new DateTime(2016, 8, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, new DateTime(2016, 8, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, 1 },
                    { 352, 16, new DateTime(2016, 8, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, new DateTime(2016, 8, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2016, 8, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), 7, 2 },
                    { 424, 67, new DateTime(2016, 9, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, new DateTime(2016, 9, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2016, 9, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, 1 },
                    { 571, 5, new DateTime(2016, 11, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, new DateTime(2016, 11, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2016, 11, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 1 },
                    { 626, 130, new DateTime(2016, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, new DateTime(2016, 12, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2016, 12, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), 7, 2 },
                    { 715, 12, new DateTime(2017, 2, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, new DateTime(2017, 2, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 6, 2 },
                    { 770, 135, new DateTime(2017, 3, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, new DateTime(2017, 3, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2017, 3, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), 9, 3 },
                    { 778, 56, new DateTime(2017, 3, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, new DateTime(2017, 3, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 9, 3 },
                    { 907, 120, new DateTime(2017, 5, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, new DateTime(2017, 5, 26, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2017, 5, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 1 },
                    { 934, 93, new DateTime(2017, 6, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, new DateTime(2017, 6, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2017, 6, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), 7, 2 },
                    { 935, 43, new DateTime(2017, 6, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, new DateTime(2017, 6, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 8, 3 },
                    { 1020, 16, new DateTime(2017, 7, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, new DateTime(2017, 7, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 6, 2 },
                    { 1252, 110, new DateTime(2017, 11, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, new DateTime(2017, 11, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2017, 11, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, 1 },
                    { 1280, 123, new DateTime(2017, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, new DateTime(2017, 12, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2017, 12, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), 9, 3 },
                    { 1322, 39, new DateTime(2017, 12, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, new DateTime(2018, 1, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2018, 1, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), 7, 2 },
                    { 1411, 109, new DateTime(2018, 3, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, new DateTime(2018, 3, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2018, 3, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 1 },
                    { 1413, 56, new DateTime(2018, 3, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, new DateTime(2018, 3, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2018, 3, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), 8, 3 },
                    { 1497, 31, new DateTime(2018, 4, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, new DateTime(2018, 4, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 1 },
                    { 1499, 120, new DateTime(2018, 4, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, new DateTime(2018, 4, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 1 },
                    { 1510, 16, new DateTime(2018, 4, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, new DateTime(2018, 4, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 6, 2 },
                    { 1519, 26, new DateTime(2018, 4, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, new DateTime(2018, 4, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 7, 2 },
                    { 1530, 110, new DateTime(2018, 4, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, new DateTime(2018, 4, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 1 },
                    { 1532, 7, new DateTime(2018, 4, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, new DateTime(2018, 4, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 7, 2 },
                    { 1544, 5, new DateTime(2018, 4, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, new DateTime(2018, 4, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 1 },
                    { 1545, 67, new DateTime(2018, 4, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, new DateTime(2018, 4, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, 1 },
                    { 1546, 91, new DateTime(2018, 4, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, new DateTime(2018, 4, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, 1 },
                    { 1550, 39, new DateTime(2018, 4, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, new DateTime(2018, 4, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 6, 2 },
                    { 1571, 80, new DateTime(2018, 4, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, new DateTime(2018, 4, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 7, 2 },
                    { 1576, 12, new DateTime(2018, 4, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, new DateTime(2018, 4, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 7, 2 },
                    { 1578, 93, new DateTime(2018, 4, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, new DateTime(2018, 4, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 7, 2 },
                    { 1584, 109, new DateTime(2018, 4, 26, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, new DateTime(2018, 4, 26, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, 1 },
                    { 1597, 56, new DateTime(2018, 4, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, new DateTime(2018, 4, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 9, 3 },
                    { 1601, 43, new DateTime(2018, 4, 29, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, new DateTime(2018, 4, 29, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 8, 3 },
                    { 1604, 7, new DateTime(2018, 6, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, new DateTime(2018, 6, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 7, 2 },
                    { 1605, 123, new DateTime(2018, 7, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, new DateTime(2018, 7, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 8, 3 },
                    { 1614, 135, new DateTime(2018, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, new DateTime(2018, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 8, 3 }
                });

            migrationBuilder.InsertData(
                table: "OrderItems",
                columns: new[] { "Id", "Discount", "ItemId", "ListPrice", "OrderId", "ProductId", "Quantity" },
                values: new object[,]
                {
                    { 1, 0.10000000000000001, 1, 2899.9899999999998, 12, 4, 2 },
                    { 2, 0.050000000000000003, 2, 1680.99, 12, 11, 1 },
                    { 3, 0.070000000000000007, 1, 1799.99, 34, 8, 2 },
                    { 4, 0.10000000000000001, 2, 1549.0, 34, 10, 2 },
                    { 5, 0.20000000000000001, 3, 429.0, 34, 17, 2 },
                    { 6, 0.10000000000000001, 1, 449.0, 104, 19, 2 },
                    { 7, 0.050000000000000003, 2, 599.99000000000001, 104, 26, 1 },
                    { 8, 0.10000000000000001, 1, 1680.99, 108, 11, 1 },
                    { 9, 0.070000000000000007, 2, 269.99000000000001, 108, 22, 2 },
                    { 10, 0.050000000000000003, 3, 599.99000000000001, 108, 16, 2 },
                    { 11, 0.10000000000000001, 1, 2899.9899999999998, 157, 4, 1 },
                    { 12, 0.070000000000000007, 2, 3999.9899999999998, 157, 7, 2 },
                    { 13, 0.070000000000000007, 1, 449.0, 162, 18, 1 },
                    { 14, 0.070000000000000007, 2, 269.99000000000001, 162, 21, 2 },
                    { 15, 0.10000000000000001, 3, 999.99000000000001, 162, 3, 2 },
                    { 16, 0.20000000000000001, 1, 2899.9899999999998, 184, 4, 1 },
                    { 17, 0.10000000000000001, 2, 1320.99, 184, 5, 1 },
                    { 18, 0.10000000000000001, 3, 269.99000000000001, 184, 14, 1 },
                    { 19, 0.10000000000000001, 1, 1680.99, 256, 11, 1 },
                    { 20, 0.050000000000000003, 2, 269.99000000000001, 256, 21, 1 },
                    { 21, 0.20000000000000001, 1, 1549.0, 264, 10, 1 },
                    { 22, 0.050000000000000003, 2, 549.99000000000001, 264, 24, 2 },
                    { 23, 0.10000000000000001, 3, 529.99000000000001, 264, 15, 2 },
                    { 24, 0.070000000000000007, 4, 999.99000000000001, 264, 3, 2 },
                    { 25, 0.050000000000000003, 1, 469.99000000000001, 350, 6, 2 },
                    { 26, 0.070000000000000007, 2, 599.99000000000001, 350, 20, 1 },
                    { 27, 0.070000000000000007, 3, 999.99000000000001, 350, 3, 1 },
                    { 28, 0.20000000000000001, 1, 1680.99, 352, 11, 1 },
                    { 29, 0.20000000000000001, 2, 269.99000000000001, 352, 14, 1 },
                    { 30, 0.10000000000000001, 1, 269.99000000000001, 424, 22, 1 },
                    { 31, 0.050000000000000003, 2, 469.99000000000001, 424, 6, 1 },
                    { 32, 0.050000000000000003, 1, 2899.9899999999998, 571, 4, 1 },
                    { 33, 0.10000000000000001, 2, 2999.9899999999998, 571, 9, 1 },
                    { 34, 0.20000000000000001, 1, 529.99000000000001, 626, 15, 1 },
                    { 35, 0.10000000000000001, 1, 4999.9899999999998, 715, 61, 2 },
                    { 36, 0.20000000000000001, 2, 5999.9899999999998, 715, 50, 1 },
                    { 37, 0.050000000000000003, 1, 470.99000000000001, 770, 110, 1 },
                    { 38, 0.20000000000000001, 2, 2299.9899999999998, 770, 42, 1 },
                    { 39, 0.20000000000000001, 3, 551.99000000000001, 770, 103, 1 },
                    { 40, 0.050000000000000003, 4, 1680.99, 770, 11, 2 },
                    { 41, 0.10000000000000001, 1, 489.99000000000001, 778, 64, 1 },
                    { 42, 0.050000000000000003, 2, 329.99000000000001, 778, 85, 1 },
                    { 43, 0.070000000000000007, 1, 109.98999999999999, 907, 84, 2 },
                    { 44, 0.070000000000000007, 2, 346.99000000000001, 907, 65, 1 },
                    { 45, 0.050000000000000003, 1, 832.99000000000001, 934, 35, 2 },
                    { 46, 0.050000000000000003, 2, 1499.99, 934, 48, 1 },
                    { 47, 0.10000000000000001, 3, 449.0, 934, 18, 1 },
                    { 48, 0.070000000000000007, 4, 4999.9899999999998, 934, 61, 1 },
                    { 49, 0.20000000000000001, 5, 5499.9899999999998, 934, 56, 2 },
                    { 50, 0.20000000000000001, 1, 346.99000000000001, 935, 65, 2 },
                    { 51, 0.070000000000000007, 2, 299.99000000000001, 935, 76, 2 },
                    { 52, 0.070000000000000007, 3, 469.99000000000001, 935, 6, 1 },
                    { 53, 0.070000000000000007, 4, 549.99000000000001, 935, 38, 1 },
                    { 54, 0.050000000000000003, 1, 599.99000000000001, 1020, 20, 2 },
                    { 55, 0.050000000000000003, 2, 416.99000000000001, 1020, 69, 2 },
                    { 56, 0.070000000000000007, 3, 529.99000000000001, 1020, 15, 1 },
                    { 57, 0.10000000000000001, 4, 1999.99, 1020, 57, 2 },
                    { 58, 0.050000000000000003, 5, 4999.9899999999998, 1020, 40, 2 },
                    { 59, 0.20000000000000001, 1, 402.99000000000001, 1252, 79, 1 },
                    { 60, 0.20000000000000001, 2, 109.98999999999999, 1252, 84, 1 },
                    { 61, 0.050000000000000003, 3, 1999.99, 1252, 57, 2 },
                    { 62, 0.070000000000000007, 1, 619.99000000000001, 1280, 72, 2 },
                    { 63, 0.050000000000000003, 2, 439.99000000000001, 1280, 74, 1 },
                    { 64, 0.070000000000000007, 3, 875.99000000000001, 1280, 52, 1 },
                    { 65, 0.20000000000000001, 4, 3499.9899999999998, 1280, 63, 1 },
                    { 66, 0.050000000000000003, 1, 2499.9899999999998, 1322, 28, 2 },
                    { 67, 0.050000000000000003, 2, 481.99000000000001, 1322, 104, 2 },
                    { 68, 0.10000000000000001, 1, 2999.9899999999998, 1411, 9, 1 },
                    { 69, 0.20000000000000001, 2, 749.99000000000001, 1411, 308, 2 },
                    { 70, 0.050000000000000003, 1, 279.99000000000001, 1413, 297, 2 },
                    { 71, 0.20000000000000001, 1, 1599.99, 1497, 141, 2 },
                    { 72, 0.10000000000000001, 2, 2999.9899999999998, 1497, 198, 2 },
                    { 73, 0.070000000000000007, 3, 3599.9899999999998, 1497, 204, 2 },
                    { 74, 0.050000000000000003, 1, 470.99000000000001, 1499, 110, 1 },
                    { 75, 0.070000000000000007, 2, 1799.99, 1499, 208, 1 },
                    { 76, 0.050000000000000003, 3, 159.99000000000001, 1499, 268, 2 },
                    { 77, 0.050000000000000003, 4, 749.99000000000001, 1499, 2, 1 },
                    { 78, 0.10000000000000001, 5, 3199.9899999999998, 1499, 171, 2 },
                    { 79, 0.050000000000000003, 1, 3199.9899999999998, 1510, 142, 2 },
                    { 80, 0.10000000000000001, 2, 449.99000000000001, 1510, 68, 1 },
                    { 81, 0.10000000000000001, 3, 2999.9899999999998, 1510, 251, 2 },
                    { 82, 0.10000000000000001, 4, 269.99000000000001, 1510, 220, 2 },
                    { 83, 0.050000000000000003, 5, 2599.0, 1510, 137, 1 },
                    { 84, 0.20000000000000001, 1, 4499.9899999999998, 1519, 150, 1 },
                    { 85, 0.20000000000000001, 2, 329.99000000000001, 1519, 85, 2 },
                    { 86, 0.070000000000000007, 3, 1499.0, 1519, 124, 2 },
                    { 87, 0.20000000000000001, 4, 346.99000000000001, 1519, 65, 1 },
                    { 88, 0.050000000000000003, 5, 289.99000000000001, 1519, 265, 2 },
                    { 89, 0.10000000000000001, 1, 269.99000000000001, 1530, 213, 2 },
                    { 90, 0.10000000000000001, 2, 749.99000000000001, 1530, 116, 1 },
                    { 91, 0.070000000000000007, 1, 2999.9899999999998, 1532, 209, 2 },
                    { 92, 0.10000000000000001, 1, 3499.9899999999998, 1544, 194, 2 },
                    { 93, 0.20000000000000001, 2, 416.99000000000001, 1544, 107, 2 },
                    { 94, 0.10000000000000001, 1, 869.99000000000001, 1545, 45, 1 },
                    { 95, 0.10000000000000001, 1, 6499.9899999999998, 1546, 156, 1 },
                    { 96, 0.10000000000000001, 2, 2799.9899999999998, 1546, 185, 2 },
                    { 97, 0.10000000000000001, 3, 749.99000000000001, 1546, 215, 1 },
                    { 98, 0.050000000000000003, 4, 499.99000000000001, 1546, 25, 1 },
                    { 99, 0.050000000000000003, 1, 559.99000000000001, 1550, 315, 2 },
                    { 100, 0.070000000000000007, 2, 659.99000000000001, 1550, 245, 1 },
                    { 101, 0.10000000000000001, 3, 2799.9899999999998, 1550, 185, 2 },
                    { 102, 0.070000000000000007, 4, 5499.9899999999998, 1550, 148, 1 },
                    { 103, 0.050000000000000003, 5, 149.99000000000001, 1550, 86, 2 },
                    { 104, 0.10000000000000001, 1, 699.99000000000001, 1571, 312, 2 },
                    { 105, 0.070000000000000007, 2, 559.99000000000001, 1571, 212, 1 },
                    { 106, 0.20000000000000001, 3, 599.99000000000001, 1571, 20, 2 },
                    { 107, 0.050000000000000003, 1, 416.99000000000001, 1576, 69, 1 },
                    { 108, 0.050000000000000003, 2, 319.99000000000001, 1576, 293, 1 },
                    { 109, 0.050000000000000003, 3, 3499.9899999999998, 1576, 202, 2 },
                    { 110, 0.070000000000000007, 1, 3599.9899999999998, 1578, 204, 2 },
                    { 111, 0.050000000000000003, 2, 899.99000000000001, 1578, 310, 1 },
                    { 112, 0.20000000000000001, 3, 749.99000000000001, 1578, 241, 2 },
                    { 113, 0.10000000000000001, 1, 869.99000000000001, 1584, 45, 2 },
                    { 114, 0.10000000000000001, 2, 899.99000000000001, 1584, 216, 2 },
                    { 115, 0.20000000000000001, 3, 5299.9899999999998, 1584, 43, 1 },
                    { 116, 0.10000000000000001, 4, 2799.9899999999998, 1584, 187, 1 },
                    { 117, 0.070000000000000007, 5, 1799.99, 1584, 147, 2 },
                    { 118, 0.070000000000000007, 1, 3199.9899999999998, 1597, 176, 1 },
                    { 119, 0.070000000000000007, 2, 2599.9899999999998, 1597, 59, 1 },
                    { 120, 0.20000000000000001, 1, 579.99000000000001, 1601, 114, 2 },
                    { 121, 0.20000000000000001, 2, 1549.0, 1601, 10, 1 },
                    { 122, 0.070000000000000007, 3, 269.99000000000001, 1601, 220, 2 },
                    { 123, 0.070000000000000007, 4, 3999.9899999999998, 1601, 7, 2 },
                    { 124, 0.10000000000000001, 5, 919.99000000000001, 1601, 180, 1 },
                    { 125, 0.10000000000000001, 1, 209.99000000000001, 1604, 271, 1 },
                    { 126, 0.10000000000000001, 1, 619.99000000000001, 1605, 72, 1 },
                    { 127, 0.20000000000000001, 2, 4499.9899999999998, 1605, 186, 1 },
                    { 128, 0.10000000000000001, 3, 1499.99, 1605, 132, 2 },
                    { 129, 0.10000000000000001, 4, 899.99000000000001, 1605, 301, 1 },
                    { 130, 0.070000000000000007, 5, 999.99000000000001, 1605, 29, 1 },
                    { 131, 0.070000000000000007, 1, 1499.0, 1614, 124, 1 },
                    { 132, 0.070000000000000007, 2, 2299.9899999999998, 1614, 159, 2 },
                    { 133, 0.20000000000000001, 3, 269.99000000000001, 1614, 213, 2 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_OrderItems_OrderId",
                table: "OrderItems",
                column: "OrderId");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_CustomerId",
                table: "Orders",
                column: "CustomerId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "OrderItems");

            migrationBuilder.DropTable(
                name: "Orders");

            migrationBuilder.DropTable(
                name: "Customers");
        }
    }
}
