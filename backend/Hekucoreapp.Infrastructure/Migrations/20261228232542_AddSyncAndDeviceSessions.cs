using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Hekucoreapp.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddSyncAndDeviceSessions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "change_number",
                table: "ledger_transactions",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddColumn<long>(
                name: "change_number",
                table: "ledger_periods",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddColumn<long>(
                name: "change_number",
                table: "ledger_locations",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddColumn<long>(
                name: "change_number",
                table: "ledger_events",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddColumn<long>(
                name: "change_number",
                table: "ledger_categories",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddColumn<long>(
                name: "change_number",
                table: "ledger_accounts",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.CreateTable(
                name: "device_sessions",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    user_id = table.Column<string>(type: "text", nullable: false),
                    device_name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    token_hash = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    previous_token_hash = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    last_used_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    expires_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    revoked_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_device_sessions", x => x.id);
                    table.ForeignKey(
                        name: "fk_device_sessions_asp_net_users_user_id",
                        column: x => x.user_id,
                        principalTable: "AspNetUsers",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ledger_change_counters",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false),
                    last_number = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_ledger_change_counters", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "ledger_synced_changes",
                columns: table => new
                {
                    change_id = table.Column<Guid>(type: "uuid", nullable: false),
                    record_id = table.Column<Guid>(type: "uuid", nullable: false),
                    version = table.Column<int>(type: "integer", nullable: false),
                    received_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_ledger_synced_changes", x => x.change_id);
                });

            // What already exists gets its numbers too, transactions last, so a phone can download it.
            migrationBuilder.Sql("""
                CREATE TEMP SEQUENCE ledger_numbers;
                UPDATE ledger_accounts SET change_number = nextval('ledger_numbers');
                UPDATE ledger_categories SET change_number = nextval('ledger_numbers');
                UPDATE ledger_locations SET change_number = nextval('ledger_numbers');
                UPDATE ledger_events SET change_number = nextval('ledger_numbers');
                UPDATE ledger_periods SET change_number = nextval('ledger_numbers');
                UPDATE ledger_transactions SET change_number = nextval('ledger_numbers');
                INSERT INTO ledger_change_counters (id, last_number) SELECT 1, last_value FROM ledger_numbers;
                DROP SEQUENCE ledger_numbers;
                """);

            migrationBuilder.CreateIndex(
                name: "ix_ledger_transactions_change_number",
                table: "ledger_transactions",
                column: "change_number");

            migrationBuilder.CreateIndex(
                name: "ix_ledger_periods_change_number",
                table: "ledger_periods",
                column: "change_number");

            migrationBuilder.CreateIndex(
                name: "ix_ledger_locations_change_number",
                table: "ledger_locations",
                column: "change_number");

            migrationBuilder.CreateIndex(
                name: "ix_ledger_events_change_number",
                table: "ledger_events",
                column: "change_number");

            migrationBuilder.CreateIndex(
                name: "ix_ledger_categories_change_number",
                table: "ledger_categories",
                column: "change_number");

            migrationBuilder.CreateIndex(
                name: "ix_ledger_accounts_change_number",
                table: "ledger_accounts",
                column: "change_number");

            migrationBuilder.CreateIndex(
                name: "ix_device_sessions_user_id",
                table: "device_sessions",
                column: "user_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "device_sessions");

            migrationBuilder.DropTable(
                name: "ledger_change_counters");

            migrationBuilder.DropTable(
                name: "ledger_synced_changes");

            migrationBuilder.DropIndex(
                name: "ix_ledger_transactions_change_number",
                table: "ledger_transactions");

            migrationBuilder.DropIndex(
                name: "ix_ledger_periods_change_number",
                table: "ledger_periods");

            migrationBuilder.DropIndex(
                name: "ix_ledger_locations_change_number",
                table: "ledger_locations");

            migrationBuilder.DropIndex(
                name: "ix_ledger_events_change_number",
                table: "ledger_events");

            migrationBuilder.DropIndex(
                name: "ix_ledger_categories_change_number",
                table: "ledger_categories");

            migrationBuilder.DropIndex(
                name: "ix_ledger_accounts_change_number",
                table: "ledger_accounts");

            migrationBuilder.DropColumn(
                name: "change_number",
                table: "ledger_transactions");

            migrationBuilder.DropColumn(
                name: "change_number",
                table: "ledger_periods");

            migrationBuilder.DropColumn(
                name: "change_number",
                table: "ledger_locations");

            migrationBuilder.DropColumn(
                name: "change_number",
                table: "ledger_events");

            migrationBuilder.DropColumn(
                name: "change_number",
                table: "ledger_categories");

            migrationBuilder.DropColumn(
                name: "change_number",
                table: "ledger_accounts");
        }
    }
}
