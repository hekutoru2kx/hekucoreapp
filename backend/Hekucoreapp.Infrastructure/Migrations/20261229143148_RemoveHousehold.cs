using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Hekucoreapp.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class RemoveHousehold : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // The module's permissions and role are data, so EF doesn't know about them.
            migrationBuilder.Sql("""
                DELETE FROM "AspNetRoleClaims" WHERE claim_type = 'LedgerPermission';
                DELETE FROM user_roles WHERE role_id IN (SELECT id FROM "AspNetRoles" WHERE name = 'HouseholdRole');
                DELETE FROM "AspNetRoles" WHERE name = 'HouseholdRole';
                """);

            migrationBuilder.DropTable(
                name: "ledger_change_counters");

            migrationBuilder.DropTable(
                name: "ledger_entries");

            migrationBuilder.DropTable(
                name: "ledger_periods");

            migrationBuilder.DropTable(
                name: "ledger_synced_changes");

            migrationBuilder.DropTable(
                name: "ledger_accounts");

            migrationBuilder.DropTable(
                name: "ledger_transactions");

            migrationBuilder.DropTable(
                name: "currencies");

            migrationBuilder.DropTable(
                name: "ledger_categories");

            migrationBuilder.DropTable(
                name: "ledger_events");

            migrationBuilder.DropTable(
                name: "ledger_locations");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "currencies",
                columns: table => new
                {
                    code = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false),
                    decimal_digits = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_currencies", x => x.code);
                });

            migrationBuilder.CreateTable(
                name: "ledger_categories",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    change_number = table.Column<long>(type: "bigint", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    created_by = table.Column<string>(type: "text", nullable: false),
                    deleted_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    is_active = table.Column<bool>(type: "boolean", nullable: false),
                    is_deleted = table.Column<bool>(type: "boolean", nullable: false),
                    name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_by = table.Column<string>(type: "text", nullable: false),
                    version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_ledger_categories", x => x.id);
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
                name: "ledger_events",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    change_number = table.Column<long>(type: "bigint", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    created_by = table.Column<string>(type: "text", nullable: false),
                    deleted_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    is_active = table.Column<bool>(type: "boolean", nullable: false),
                    is_deleted = table.Column<bool>(type: "boolean", nullable: false),
                    name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_by = table.Column<string>(type: "text", nullable: false),
                    version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_ledger_events", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "ledger_locations",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    change_number = table.Column<long>(type: "bigint", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    created_by = table.Column<string>(type: "text", nullable: false),
                    deleted_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    is_active = table.Column<bool>(type: "boolean", nullable: false),
                    is_deleted = table.Column<bool>(type: "boolean", nullable: false),
                    name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_by = table.Column<string>(type: "text", nullable: false),
                    version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_ledger_locations", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "ledger_periods",
                columns: table => new
                {
                    code = table.Column<int>(type: "integer", nullable: false),
                    change_number = table.Column<long>(type: "bigint", nullable: false),
                    closed_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    created_by = table.Column<string>(type: "text", nullable: false),
                    status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_by = table.Column<string>(type: "text", nullable: false),
                    version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_ledger_periods", x => x.code);
                });

            migrationBuilder.CreateTable(
                name: "ledger_synced_changes",
                columns: table => new
                {
                    change_id = table.Column<Guid>(type: "uuid", nullable: false),
                    received_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    record_id = table.Column<Guid>(type: "uuid", nullable: false),
                    version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_ledger_synced_changes", x => x.change_id);
                });

            migrationBuilder.CreateTable(
                name: "ledger_accounts",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    currency_code = table.Column<string>(type: "character varying(3)", nullable: false),
                    person_id = table.Column<int>(type: "integer", nullable: true),
                    change_number = table.Column<long>(type: "bigint", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    created_by = table.Column<string>(type: "text", nullable: false),
                    deleted_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    is_active = table.Column<bool>(type: "boolean", nullable: false),
                    is_deleted = table.Column<bool>(type: "boolean", nullable: false),
                    name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    type = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_by = table.Column<string>(type: "text", nullable: false),
                    version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_ledger_accounts", x => x.id);
                    table.ForeignKey(
                        name: "fk_ledger_accounts_currencies_currency_code",
                        column: x => x.currency_code,
                        principalTable: "currencies",
                        principalColumn: "code",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_ledger_accounts_persons_person_id",
                        column: x => x.person_id,
                        principalTable: "persons",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ledger_transactions",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    actor_person_id = table.Column<int>(type: "integer", nullable: true),
                    category_id = table.Column<Guid>(type: "uuid", nullable: true),
                    event_id = table.Column<Guid>(type: "uuid", nullable: true),
                    location_id = table.Column<Guid>(type: "uuid", nullable: true),
                    change_number = table.Column<long>(type: "bigint", nullable: false),
                    comments = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    created_by = table.Column<string>(type: "text", nullable: false),
                    date = table.Column<DateOnly>(type: "date", nullable: false),
                    deleted_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    description = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                    is_deleted = table.Column<bool>(type: "boolean", nullable: false),
                    period_code = table.Column<int>(type: "integer", nullable: false),
                    status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    type = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_by = table.Column<string>(type: "text", nullable: false),
                    version = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_ledger_transactions", x => x.id);
                    table.ForeignKey(
                        name: "fk_ledger_transactions_ledger_categories_category_id",
                        column: x => x.category_id,
                        principalTable: "ledger_categories",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_ledger_transactions_ledger_events_event_id",
                        column: x => x.event_id,
                        principalTable: "ledger_events",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_ledger_transactions_ledger_locations_location_id",
                        column: x => x.location_id,
                        principalTable: "ledger_locations",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_ledger_transactions_persons_actor_person_id",
                        column: x => x.actor_person_id,
                        principalTable: "persons",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ledger_entries",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    account_id = table.Column<Guid>(type: "uuid", nullable: false),
                    transaction_id = table.Column<Guid>(type: "uuid", nullable: false),
                    cash = table.Column<long>(type: "bigint", nullable: false),
                    credit = table.Column<long>(type: "bigint", nullable: false),
                    position = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_ledger_entries", x => x.id);
                    table.ForeignKey(
                        name: "fk_ledger_entries_ledger_accounts_account_id",
                        column: x => x.account_id,
                        principalTable: "ledger_accounts",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_ledger_entries_ledger_transactions_transaction_id",
                        column: x => x.transaction_id,
                        principalTable: "ledger_transactions",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "currencies",
                columns: new[] { "code", "decimal_digits" },
                values: new object[,]
                {
                    { "COP", 2 },
                    { "EUR", 2 },
                    { "MXN", 2 },
                    { "PEN", 2 },
                    { "USD", 2 }
                });

            migrationBuilder.CreateIndex(
                name: "ix_ledger_accounts_change_number",
                table: "ledger_accounts",
                column: "change_number");

            migrationBuilder.CreateIndex(
                name: "ix_ledger_accounts_created_at",
                table: "ledger_accounts",
                column: "created_at");

            migrationBuilder.CreateIndex(
                name: "ix_ledger_accounts_currency_code",
                table: "ledger_accounts",
                column: "currency_code");

            migrationBuilder.CreateIndex(
                name: "ix_ledger_accounts_name",
                table: "ledger_accounts",
                column: "name",
                unique: true,
                filter: "is_deleted = false");

            migrationBuilder.CreateIndex(
                name: "ix_ledger_accounts_person_id",
                table: "ledger_accounts",
                column: "person_id");

            migrationBuilder.CreateIndex(
                name: "ix_ledger_accounts_updated_at",
                table: "ledger_accounts",
                column: "updated_at");

            migrationBuilder.CreateIndex(
                name: "ix_ledger_categories_change_number",
                table: "ledger_categories",
                column: "change_number");

            migrationBuilder.CreateIndex(
                name: "ix_ledger_categories_created_at",
                table: "ledger_categories",
                column: "created_at");

            migrationBuilder.CreateIndex(
                name: "ix_ledger_categories_name",
                table: "ledger_categories",
                column: "name",
                unique: true,
                filter: "is_deleted = false");

            migrationBuilder.CreateIndex(
                name: "ix_ledger_categories_updated_at",
                table: "ledger_categories",
                column: "updated_at");

            migrationBuilder.CreateIndex(
                name: "ix_ledger_entries_account_id",
                table: "ledger_entries",
                column: "account_id");

            migrationBuilder.CreateIndex(
                name: "ix_ledger_entries_transaction_id",
                table: "ledger_entries",
                column: "transaction_id");

            migrationBuilder.CreateIndex(
                name: "ix_ledger_events_change_number",
                table: "ledger_events",
                column: "change_number");

            migrationBuilder.CreateIndex(
                name: "ix_ledger_events_created_at",
                table: "ledger_events",
                column: "created_at");

            migrationBuilder.CreateIndex(
                name: "ix_ledger_events_name",
                table: "ledger_events",
                column: "name",
                unique: true,
                filter: "is_deleted = false");

            migrationBuilder.CreateIndex(
                name: "ix_ledger_events_updated_at",
                table: "ledger_events",
                column: "updated_at");

            migrationBuilder.CreateIndex(
                name: "ix_ledger_locations_change_number",
                table: "ledger_locations",
                column: "change_number");

            migrationBuilder.CreateIndex(
                name: "ix_ledger_locations_created_at",
                table: "ledger_locations",
                column: "created_at");

            migrationBuilder.CreateIndex(
                name: "ix_ledger_locations_name",
                table: "ledger_locations",
                column: "name",
                unique: true,
                filter: "is_deleted = false");

            migrationBuilder.CreateIndex(
                name: "ix_ledger_locations_updated_at",
                table: "ledger_locations",
                column: "updated_at");

            migrationBuilder.CreateIndex(
                name: "ix_ledger_periods_change_number",
                table: "ledger_periods",
                column: "change_number");

            migrationBuilder.CreateIndex(
                name: "ix_ledger_periods_created_at",
                table: "ledger_periods",
                column: "created_at");

            migrationBuilder.CreateIndex(
                name: "ix_ledger_periods_updated_at",
                table: "ledger_periods",
                column: "updated_at");

            migrationBuilder.CreateIndex(
                name: "ix_ledger_transactions_actor_person_id",
                table: "ledger_transactions",
                column: "actor_person_id");

            migrationBuilder.CreateIndex(
                name: "ix_ledger_transactions_category_id",
                table: "ledger_transactions",
                column: "category_id");

            migrationBuilder.CreateIndex(
                name: "ix_ledger_transactions_change_number",
                table: "ledger_transactions",
                column: "change_number");

            migrationBuilder.CreateIndex(
                name: "ix_ledger_transactions_created_at",
                table: "ledger_transactions",
                column: "created_at");

            migrationBuilder.CreateIndex(
                name: "ix_ledger_transactions_date",
                table: "ledger_transactions",
                column: "date");

            migrationBuilder.CreateIndex(
                name: "ix_ledger_transactions_event_id",
                table: "ledger_transactions",
                column: "event_id");

            migrationBuilder.CreateIndex(
                name: "ix_ledger_transactions_location_id",
                table: "ledger_transactions",
                column: "location_id");

            migrationBuilder.CreateIndex(
                name: "ix_ledger_transactions_period_code",
                table: "ledger_transactions",
                column: "period_code");

            migrationBuilder.CreateIndex(
                name: "ix_ledger_transactions_updated_at",
                table: "ledger_transactions",
                column: "updated_at");
        }
    }
}
