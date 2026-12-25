using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace ApiIndia.Api.Data.Migrations
{
    /// <inheritdoc />
    public partial class HelplineAndHolidayTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "categories",
                columns: table => new
                {
                    code = table.Column<string>(type: "text", nullable: false),
                    name = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_categories", x => x.code);
                });

            migrationBuilder.CreateTable(
                name: "holidays",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    name = table.Column<string>(type: "text", nullable: false),
                    hindi_name = table.Column<string>(type: "text", nullable: true),
                    local_name = table.Column<string>(type: "text", nullable: true),
                    date = table.Column<DateOnly>(type: "date", nullable: false),
                    holiday_type = table.Column<string>(type: "text", nullable: false),
                    is_national = table.Column<bool>(type: "boolean", nullable: false),
                    state_code = table.Column<int>(type: "integer", nullable: true),
                    source_url = table.Column<string>(type: "text", nullable: false),
                    fetched_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    last_verified_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    status = table.Column<string>(type: "text", nullable: false, defaultValue: "pending")
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_holidays", x => x.id);
                    table.CheckConstraint("ck_holidays_national_or_state", "is_national = (state_code IS NULL)");
                    table.CheckConstraint("ck_holidays_status", "status IN ('pending', 'approved')");
                    table.CheckConstraint("ck_holidays_type", "holiday_type IN ('gazetted', 'restricted', 'public', 'bank')");
                    table.ForeignKey(
                        name: "fk_holidays_states_state_code",
                        column: x => x.state_code,
                        principalTable: "states",
                        principalColumn: "code",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "helplines",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    name = table.Column<string>(type: "text", nullable: false),
                    number = table.Column<string>(type: "text", nullable: false),
                    category_code = table.Column<string>(type: "text", nullable: false),
                    description = table.Column<string>(type: "text", nullable: true),
                    is_24x7 = table.Column<bool>(type: "boolean", nullable: false),
                    opens_at = table.Column<TimeOnly>(type: "time without time zone", nullable: true),
                    closes_at = table.Column<TimeOnly>(type: "time without time zone", nullable: true),
                    is_toll_free = table.Column<bool>(type: "boolean", nullable: false),
                    is_national = table.Column<bool>(type: "boolean", nullable: false),
                    state_code = table.Column<int>(type: "integer", nullable: true),
                    source_url = table.Column<string>(type: "text", nullable: false),
                    fetched_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    last_verified_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    status = table.Column<string>(type: "text", nullable: false, defaultValue: "pending")
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_helplines", x => x.id);
                    table.CheckConstraint("ck_helplines_24x7_has_no_times", "NOT is_24x7 OR (opens_at IS NULL AND closes_at IS NULL)");
                    table.CheckConstraint("ck_helplines_both_times_or_none", "(opens_at IS NULL) = (closes_at IS NULL)");
                    table.CheckConstraint("ck_helplines_national_or_state", "is_national = (state_code IS NULL)");
                    table.CheckConstraint("ck_helplines_status", "status IN ('pending', 'approved')");
                    table.ForeignKey(
                        name: "fk_helplines_categories_category_code",
                        column: x => x.category_code,
                        principalTable: "categories",
                        principalColumn: "code",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_helplines_states_state_code",
                        column: x => x.state_code,
                        principalTable: "states",
                        principalColumn: "code",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "ix_helplines_category_code",
                table: "helplines",
                column: "category_code");

            migrationBuilder.CreateIndex(
                name: "ix_helplines_state_code",
                table: "helplines",
                column: "state_code");

            migrationBuilder.CreateIndex(
                name: "ux_helplines_state_number_category",
                table: "helplines",
                columns: new[] { "state_code", "number", "category_code" },
                unique: true)
                .Annotation("Npgsql:NullsDistinct", false);

            migrationBuilder.CreateIndex(
                name: "ix_holidays_state_code",
                table: "holidays",
                column: "state_code");

            migrationBuilder.CreateIndex(
                name: "ux_holidays_state_date_name_type",
                table: "holidays",
                columns: new[] { "state_code", "date", "name", "holiday_type" },
                unique: true)
                .Annotation("Npgsql:NullsDistinct", false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "helplines");

            migrationBuilder.DropTable(
                name: "holidays");

            migrationBuilder.DropTable(
                name: "categories");
        }
    }
}
