using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Hekucoreapp.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class StoreBirthdayWithoutTimeZone : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Raw SQL instead of AlterColumn, which converts using the session's time zone: outside UTC
            // that could move an existing birthday to the day before.
            migrationBuilder.Sql("ALTER TABLE persons ALTER COLUMN birthday TYPE timestamp without time zone USING birthday AT TIME ZONE 'UTC';");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("ALTER TABLE persons ALTER COLUMN birthday TYPE timestamp with time zone USING birthday AT TIME ZONE 'UTC';");
        }
    }
}
