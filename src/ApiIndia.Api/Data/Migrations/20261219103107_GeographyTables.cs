using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace ApiIndia.Api.Data.Migrations
{
    /// <inheritdoc />
    public partial class GeographyTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "local_body_types",
                columns: table => new
                {
                    code = table.Column<string>(type: "text", nullable: false),
                    name = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_local_body_types", x => x.code);
                });

            migrationBuilder.CreateTable(
                name: "states",
                columns: table => new
                {
                    code = table.Column<int>(type: "integer", nullable: false),
                    is_union_territory = table.Column<bool>(type: "boolean", nullable: false),
                    name = table.Column<string>(type: "text", nullable: false),
                    local_name = table.Column<string>(type: "text", nullable: true),
                    aliases = table.Column<string[]>(type: "text[]", nullable: false, defaultValueSql: "'{}'"),
                    valid_from = table.Column<DateOnly>(type: "date", nullable: true),
                    valid_to = table.Column<DateOnly>(type: "date", nullable: true),
                    source_url = table.Column<string>(type: "text", nullable: false),
                    fetched_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    last_verified_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    status = table.Column<string>(type: "text", nullable: false, defaultValue: "pending")
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_states", x => x.code);
                    table.CheckConstraint("ck_states_status", "status IN ('pending', 'approved')");
                    table.CheckConstraint("ck_states_validity", "valid_to >= valid_from");
                });

            migrationBuilder.CreateTable(
                name: "districts",
                columns: table => new
                {
                    code = table.Column<int>(type: "integer", nullable: false),
                    state_code = table.Column<int>(type: "integer", nullable: false),
                    name = table.Column<string>(type: "text", nullable: false),
                    local_name = table.Column<string>(type: "text", nullable: true),
                    aliases = table.Column<string[]>(type: "text[]", nullable: false, defaultValueSql: "'{}'"),
                    valid_from = table.Column<DateOnly>(type: "date", nullable: true),
                    valid_to = table.Column<DateOnly>(type: "date", nullable: true),
                    source_url = table.Column<string>(type: "text", nullable: false),
                    fetched_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    last_verified_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    status = table.Column<string>(type: "text", nullable: false, defaultValue: "pending")
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_districts", x => x.code);
                    table.CheckConstraint("ck_districts_status", "status IN ('pending', 'approved')");
                    table.CheckConstraint("ck_districts_validity", "valid_to >= valid_from");
                    table.ForeignKey(
                        name: "fk_districts_states_state_code",
                        column: x => x.state_code,
                        principalTable: "states",
                        principalColumn: "code",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "urban_local_bodies",
                columns: table => new
                {
                    code = table.Column<int>(type: "integer", nullable: false),
                    state_code = table.Column<int>(type: "integer", nullable: false),
                    local_body_type_code = table.Column<string>(type: "text", nullable: false),
                    name = table.Column<string>(type: "text", nullable: false),
                    local_name = table.Column<string>(type: "text", nullable: true),
                    aliases = table.Column<string[]>(type: "text[]", nullable: false, defaultValueSql: "'{}'"),
                    valid_from = table.Column<DateOnly>(type: "date", nullable: true),
                    valid_to = table.Column<DateOnly>(type: "date", nullable: true),
                    source_url = table.Column<string>(type: "text", nullable: false),
                    fetched_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    last_verified_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    status = table.Column<string>(type: "text", nullable: false, defaultValue: "pending")
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_urban_local_bodies", x => x.code);
                    table.CheckConstraint("ck_urban_local_bodies_status", "status IN ('pending', 'approved')");
                    table.CheckConstraint("ck_urban_local_bodies_validity", "valid_to >= valid_from");
                    table.ForeignKey(
                        name: "fk_urban_local_bodies_local_body_types_local_body_type_code",
                        column: x => x.local_body_type_code,
                        principalTable: "local_body_types",
                        principalColumn: "code",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_urban_local_bodies_states_state_code",
                        column: x => x.state_code,
                        principalTable: "states",
                        principalColumn: "code",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "sub_districts",
                columns: table => new
                {
                    code = table.Column<int>(type: "integer", nullable: false),
                    district_code = table.Column<int>(type: "integer", nullable: false),
                    name = table.Column<string>(type: "text", nullable: false),
                    local_name = table.Column<string>(type: "text", nullable: true),
                    aliases = table.Column<string[]>(type: "text[]", nullable: false, defaultValueSql: "'{}'"),
                    valid_from = table.Column<DateOnly>(type: "date", nullable: true),
                    valid_to = table.Column<DateOnly>(type: "date", nullable: true),
                    source_url = table.Column<string>(type: "text", nullable: false),
                    fetched_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    last_verified_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    status = table.Column<string>(type: "text", nullable: false, defaultValue: "pending")
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_sub_districts", x => x.code);
                    table.CheckConstraint("ck_sub_districts_status", "status IN ('pending', 'approved')");
                    table.CheckConstraint("ck_sub_districts_validity", "valid_to >= valid_from");
                    table.ForeignKey(
                        name: "fk_sub_districts_districts_district_code",
                        column: x => x.district_code,
                        principalTable: "districts",
                        principalColumn: "code",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "villages",
                columns: table => new
                {
                    code = table.Column<int>(type: "integer", nullable: false),
                    sub_district_code = table.Column<int>(type: "integer", nullable: false),
                    name = table.Column<string>(type: "text", nullable: false),
                    local_name = table.Column<string>(type: "text", nullable: true),
                    aliases = table.Column<string[]>(type: "text[]", nullable: false, defaultValueSql: "'{}'"),
                    valid_from = table.Column<DateOnly>(type: "date", nullable: true),
                    valid_to = table.Column<DateOnly>(type: "date", nullable: true),
                    source_url = table.Column<string>(type: "text", nullable: false),
                    fetched_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    last_verified_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    status = table.Column<string>(type: "text", nullable: false, defaultValue: "pending")
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_villages", x => x.code);
                    table.CheckConstraint("ck_villages_status", "status IN ('pending', 'approved')");
                    table.CheckConstraint("ck_villages_validity", "valid_to >= valid_from");
                    table.ForeignKey(
                        name: "fk_villages_sub_districts_sub_district_code",
                        column: x => x.sub_district_code,
                        principalTable: "sub_districts",
                        principalColumn: "code",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "census_codes",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    code = table.Column<string>(type: "text", nullable: false),
                    state_code = table.Column<int>(type: "integer", nullable: true),
                    district_code = table.Column<int>(type: "integer", nullable: true),
                    sub_district_code = table.Column<int>(type: "integer", nullable: true),
                    village_code = table.Column<int>(type: "integer", nullable: true),
                    local_body_code = table.Column<int>(type: "integer", nullable: true),
                    census_year = table.Column<short>(type: "smallint", nullable: false),
                    source_url = table.Column<string>(type: "text", nullable: false),
                    fetched_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    last_verified_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    status = table.Column<string>(type: "text", nullable: false, defaultValue: "pending")
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_census_codes", x => x.id);
                    table.CheckConstraint("ck_census_codes_one_place", "num_nonnulls(state_code, district_code, sub_district_code, village_code, local_body_code) = 1");
                    table.CheckConstraint("ck_census_codes_status", "status IN ('pending', 'approved')");
                    table.ForeignKey(
                        name: "fk_census_codes_districts_district_code",
                        column: x => x.district_code,
                        principalTable: "districts",
                        principalColumn: "code",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_census_codes_states_state_code",
                        column: x => x.state_code,
                        principalTable: "states",
                        principalColumn: "code",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_census_codes_sub_districts_sub_district_code",
                        column: x => x.sub_district_code,
                        principalTable: "sub_districts",
                        principalColumn: "code",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_census_codes_urban_local_bodies_local_body_code",
                        column: x => x.local_body_code,
                        principalTable: "urban_local_bodies",
                        principalColumn: "code",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_census_codes_villages_village_code",
                        column: x => x.village_code,
                        principalTable: "villages",
                        principalColumn: "code",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "population_history",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    state_code = table.Column<int>(type: "integer", nullable: true),
                    district_code = table.Column<int>(type: "integer", nullable: true),
                    sub_district_code = table.Column<int>(type: "integer", nullable: true),
                    village_code = table.Column<int>(type: "integer", nullable: true),
                    local_body_code = table.Column<int>(type: "integer", nullable: true),
                    boundary_year = table.Column<short>(type: "smallint", nullable: false),
                    data_source = table.Column<string>(type: "text", nullable: false),
                    figure_type = table.Column<string>(type: "text", nullable: false),
                    is_census_town = table.Column<bool>(type: "boolean", nullable: true),
                    population = table.Column<long>(type: "bigint", nullable: false),
                    reference_date = table.Column<DateOnly>(type: "date", nullable: true),
                    reference_year = table.Column<short>(type: "smallint", nullable: false),
                    residence = table.Column<string>(type: "text", nullable: false),
                    source_url = table.Column<string>(type: "text", nullable: false),
                    fetched_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    last_verified_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    status = table.Column<string>(type: "text", nullable: false, defaultValue: "pending")
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_population_history", x => x.id);
                    table.CheckConstraint("ck_population_history_census_town", "is_census_town IS NULL OR village_code IS NOT NULL");
                    table.CheckConstraint("ck_population_history_figure_type", "figure_type IN ('census', 'provisional', 'projection', 'estimate', 'derived')");
                    table.CheckConstraint("ck_population_history_one_place", "num_nonnulls(state_code, district_code, sub_district_code, village_code, local_body_code) = 1");
                    table.CheckConstraint("ck_population_history_population", "population >= 0");
                    table.CheckConstraint("ck_population_history_residence", "residence IN ('total', 'rural', 'urban')");
                    table.CheckConstraint("ck_population_history_status", "status IN ('pending', 'approved')");
                    table.ForeignKey(
                        name: "fk_population_history_districts_district_code",
                        column: x => x.district_code,
                        principalTable: "districts",
                        principalColumn: "code",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_population_history_states_state_code",
                        column: x => x.state_code,
                        principalTable: "states",
                        principalColumn: "code",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_population_history_sub_districts_sub_district_code",
                        column: x => x.sub_district_code,
                        principalTable: "sub_districts",
                        principalColumn: "code",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_population_history_urban_local_bodies_local_body_code",
                        column: x => x.local_body_code,
                        principalTable: "urban_local_bodies",
                        principalColumn: "code",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_population_history_villages_village_code",
                        column: x => x.village_code,
                        principalTable: "villages",
                        principalColumn: "code",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ulb_coverage",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    district_code = table.Column<int>(type: "integer", nullable: true),
                    sub_district_code = table.Column<int>(type: "integer", nullable: true),
                    village_code = table.Column<int>(type: "integer", nullable: true),
                    local_body_code = table.Column<int>(type: "integer", nullable: false),
                    coverage_type = table.Column<string>(type: "text", nullable: true),
                    valid_from = table.Column<DateOnly>(type: "date", nullable: true),
                    valid_to = table.Column<DateOnly>(type: "date", nullable: true),
                    source_url = table.Column<string>(type: "text", nullable: false),
                    fetched_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    last_verified_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    status = table.Column<string>(type: "text", nullable: false, defaultValue: "pending")
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_ulb_coverage", x => x.id);
                    table.CheckConstraint("ck_ulb_coverage_one_place", "num_nonnulls(district_code, sub_district_code, village_code) = 1");
                    table.CheckConstraint("ck_ulb_coverage_status", "status IN ('pending', 'approved')");
                    table.CheckConstraint("ck_ulb_coverage_type", "coverage_type IN ('full', 'part')");
                    table.CheckConstraint("ck_ulb_coverage_validity", "valid_to >= valid_from");
                    table.ForeignKey(
                        name: "fk_ulb_coverage_districts_district_code",
                        column: x => x.district_code,
                        principalTable: "districts",
                        principalColumn: "code",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_ulb_coverage_sub_districts_sub_district_code",
                        column: x => x.sub_district_code,
                        principalTable: "sub_districts",
                        principalColumn: "code",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_ulb_coverage_urban_local_bodies_local_body_code",
                        column: x => x.local_body_code,
                        principalTable: "urban_local_bodies",
                        principalColumn: "code",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_ulb_coverage_villages_village_code",
                        column: x => x.village_code,
                        principalTable: "villages",
                        principalColumn: "code",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "ix_census_codes_census_year_code",
                table: "census_codes",
                columns: new[] { "census_year", "code" });

            migrationBuilder.CreateIndex(
                name: "ix_census_codes_district_code",
                table: "census_codes",
                column: "district_code");

            migrationBuilder.CreateIndex(
                name: "ix_census_codes_local_body_code",
                table: "census_codes",
                column: "local_body_code");

            migrationBuilder.CreateIndex(
                name: "ix_census_codes_state_code",
                table: "census_codes",
                column: "state_code");

            migrationBuilder.CreateIndex(
                name: "ix_census_codes_sub_district_code",
                table: "census_codes",
                column: "sub_district_code");

            migrationBuilder.CreateIndex(
                name: "ix_census_codes_village_code",
                table: "census_codes",
                column: "village_code");

            migrationBuilder.CreateIndex(
                name: "ux_census_codes_place_year",
                table: "census_codes",
                columns: new[] { "state_code", "district_code", "sub_district_code", "village_code", "local_body_code", "census_year" },
                unique: true)
                .Annotation("Npgsql:NullsDistinct", false);

            migrationBuilder.CreateIndex(
                name: "ix_districts_state_code",
                table: "districts",
                column: "state_code");

            migrationBuilder.CreateIndex(
                name: "ix_population_history_district_code",
                table: "population_history",
                column: "district_code");

            migrationBuilder.CreateIndex(
                name: "ix_population_history_local_body_code",
                table: "population_history",
                column: "local_body_code");

            migrationBuilder.CreateIndex(
                name: "ix_population_history_state_code",
                table: "population_history",
                column: "state_code");

            migrationBuilder.CreateIndex(
                name: "ix_population_history_sub_district_code",
                table: "population_history",
                column: "sub_district_code");

            migrationBuilder.CreateIndex(
                name: "ix_population_history_village_code",
                table: "population_history",
                column: "village_code");

            migrationBuilder.CreateIndex(
                name: "ux_population_history_figure",
                table: "population_history",
                columns: new[] { "state_code", "district_code", "sub_district_code", "village_code", "local_body_code", "reference_year", "residence", "figure_type", "boundary_year", "data_source" },
                unique: true)
                .Annotation("Npgsql:NullsDistinct", false);

            migrationBuilder.CreateIndex(
                name: "ix_sub_districts_district_code",
                table: "sub_districts",
                column: "district_code");

            migrationBuilder.CreateIndex(
                name: "ix_ulb_coverage_district_code",
                table: "ulb_coverage",
                column: "district_code");

            migrationBuilder.CreateIndex(
                name: "ix_ulb_coverage_local_body_code",
                table: "ulb_coverage",
                column: "local_body_code");

            migrationBuilder.CreateIndex(
                name: "ix_ulb_coverage_sub_district_code",
                table: "ulb_coverage",
                column: "sub_district_code");

            migrationBuilder.CreateIndex(
                name: "ix_ulb_coverage_village_code",
                table: "ulb_coverage",
                column: "village_code");

            migrationBuilder.CreateIndex(
                name: "ux_ulb_coverage_place",
                table: "ulb_coverage",
                columns: new[] { "local_body_code", "district_code", "sub_district_code", "village_code", "valid_from" },
                unique: true)
                .Annotation("Npgsql:NullsDistinct", false);

            migrationBuilder.CreateIndex(
                name: "ix_urban_local_bodies_local_body_type_code",
                table: "urban_local_bodies",
                column: "local_body_type_code");

            migrationBuilder.CreateIndex(
                name: "ix_urban_local_bodies_state_code",
                table: "urban_local_bodies",
                column: "state_code");

            migrationBuilder.CreateIndex(
                name: "ix_villages_sub_district_code",
                table: "villages",
                column: "sub_district_code");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "census_codes");

            migrationBuilder.DropTable(
                name: "population_history");

            migrationBuilder.DropTable(
                name: "ulb_coverage");

            migrationBuilder.DropTable(
                name: "urban_local_bodies");

            migrationBuilder.DropTable(
                name: "villages");

            migrationBuilder.DropTable(
                name: "local_body_types");

            migrationBuilder.DropTable(
                name: "sub_districts");

            migrationBuilder.DropTable(
                name: "districts");

            migrationBuilder.DropTable(
                name: "states");
        }
    }
}
