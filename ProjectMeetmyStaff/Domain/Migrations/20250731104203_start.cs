using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Domain.Migrations
{
    /// <inheritdoc />
    public partial class start : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AuthUser",
                columns: table => new
                {
                    Uid = table.Column<int>(type: "int", nullable: false),
                    Role = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Password = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__AuthUser__C5B69A4A2BE2D602", x => x.Uid);
                });

            migrationBuilder.CreateTable(
                name: "Service_category",
                columns: table => new
                {
                    Category_id = table.Column<int>(type: "int", nullable: false),
                    Category_name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Service___6DB28136DC6E56C1", x => x.Category_id);
                });

            migrationBuilder.CreateTable(
                name: "Skill",
                columns: table => new
                {
                    Skill_id = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Skill__B4AAE6884C7CC3DD", x => x.Skill_id);
                });

            migrationBuilder.CreateTable(
                name: "Admin",
                columns: table => new
                {
                    Admin_id = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Password = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    Uid = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Admin__4A311D2F977C85B0", x => x.Admin_id);
                    table.ForeignKey(
                        name: "FK__Admin__Uid__3B75D760",
                        column: x => x.Uid,
                        principalTable: "AuthUser",
                        principalColumn: "Uid");
                });

            migrationBuilder.CreateTable(
                name: "Customer",
                columns: table => new
                {
                    C_id = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Password = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    Phone_no = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    Location = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    Uid = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Customer__A9FAE80A8BD4CAC6", x => x.C_id);
                    table.ForeignKey(
                        name: "FK__Customer__Uid__44FF419A",
                        column: x => x.Uid,
                        principalTable: "AuthUser",
                        principalColumn: "Uid");
                });

            migrationBuilder.CreateTable(
                name: "Worker",
                columns: table => new
                {
                    Worker_id = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Password = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    Address = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    Phone_no = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    Photo = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    Id_proof = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    Location = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    Status = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Uid = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Worker__F35D9BFC6F1B8117", x => x.Worker_id);
                    table.ForeignKey(
                        name: "FK__Worker__Uid__48CFD27E",
                        column: x => x.Uid,
                        principalTable: "AuthUser",
                        principalColumn: "Uid");
                });

            migrationBuilder.CreateTable(
                name: "Services",
                columns: table => new
                {
                    s_id = table.Column<int>(type: "int", nullable: false),
                    Worker_id = table.Column<int>(type: "int", nullable: true),
                    Service_name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Location = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    C_id = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Services__2F3684F4F6B20A64", x => x.s_id);
                    table.ForeignKey(
                        name: "FK__Services__C_id__4CA06362",
                        column: x => x.C_id,
                        principalTable: "Customer",
                        principalColumn: "C_id");
                    table.ForeignKey(
                        name: "FK__Services__Worker__4BAC3F29",
                        column: x => x.Worker_id,
                        principalTable: "Worker",
                        principalColumn: "Worker_id");
                });

            migrationBuilder.CreateTable(
                name: "Worker_skill",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false),
                    Skill_id = table.Column<int>(type: "int", nullable: true),
                    Worker_id = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Worker_s__3214EC07678289DC", x => x.Id);
                    table.ForeignKey(
                        name: "FK__Worker_sk__Skill__5070F446",
                        column: x => x.Skill_id,
                        principalTable: "Skill",
                        principalColumn: "Skill_id");
                    table.ForeignKey(
                        name: "FK__Worker_sk__Worke__5165187F",
                        column: x => x.Worker_id,
                        principalTable: "Worker",
                        principalColumn: "Worker_id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_Admin_Uid",
                table: "Admin",
                column: "Uid");

            migrationBuilder.CreateIndex(
                name: "UQ__Admin__A9D1053493F76F6F",
                table: "Admin",
                column: "Email",
                unique: true,
                filter: "[Email] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "UQ__AuthUser__A9D10534FD475643",
                table: "AuthUser",
                column: "Email",
                unique: true,
                filter: "[Email] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Customer_Uid",
                table: "Customer",
                column: "Uid");

            migrationBuilder.CreateIndex(
                name: "UQ__Customer__A9D105347DC64802",
                table: "Customer",
                column: "Email",
                unique: true,
                filter: "[Email] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "UQ__Service___871F43436A4A3095",
                table: "Service_category",
                column: "Category_name",
                unique: true,
                filter: "[Category_name] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Services_C_id",
                table: "Services",
                column: "C_id");

            migrationBuilder.CreateIndex(
                name: "IX_Services_Worker_id",
                table: "Services",
                column: "Worker_id");

            migrationBuilder.CreateIndex(
                name: "UQ__Skill__737584F67969CBE1",
                table: "Skill",
                column: "Name",
                unique: true,
                filter: "[Name] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Worker_Uid",
                table: "Worker",
                column: "Uid");

            migrationBuilder.CreateIndex(
                name: "UQ__Worker__A9D10534D40A858B",
                table: "Worker",
                column: "Email",
                unique: true,
                filter: "[Email] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Worker_skill_Skill_id",
                table: "Worker_skill",
                column: "Skill_id");

            migrationBuilder.CreateIndex(
                name: "UQ__Worker_s__68173595453414BE",
                table: "Worker_skill",
                columns: new[] { "Worker_id", "Skill_id" },
                unique: true,
                filter: "[Worker_id] IS NOT NULL AND [Skill_id] IS NOT NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Admin");

            migrationBuilder.DropTable(
                name: "Service_category");

            migrationBuilder.DropTable(
                name: "Services");

            migrationBuilder.DropTable(
                name: "Worker_skill");

            migrationBuilder.DropTable(
                name: "Customer");

            migrationBuilder.DropTable(
                name: "Skill");

            migrationBuilder.DropTable(
                name: "Worker");

            migrationBuilder.DropTable(
                name: "AuthUser");
        }
    }
}
