using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace ClientDeck.Core.Migrations;

[DbContext(typeof(ApplicationDbContext))]
[Migration("20261207000000_AddServiceRequests")]
public class AddServiceRequests : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        // Development databases can already have this table from EnsureCreated.
        if (migrationBuilder.ActiveProvider == "Microsoft.EntityFrameworkCore.Sqlite")
        {
            migrationBuilder.Sql("""
                CREATE TABLE IF NOT EXISTS "ServiceRequests" (
                    "Id" INTEGER NOT NULL CONSTRAINT "PK_ServiceRequests" PRIMARY KEY AUTOINCREMENT,
                    "Title" TEXT NOT NULL,
                    "Description" TEXT NOT NULL,
                    "Status" INTEGER NOT NULL,
                    "ClientId" TEXT NOT NULL REFERENCES "AspNetUsers" ("Id"),
                    "CreatedAt" TEXT NOT NULL
                );
                CREATE INDEX IF NOT EXISTS "IX_ServiceRequests_ClientId" ON "ServiceRequests" ("ClientId");
                """);
        }
        else
        {
            migrationBuilder.Sql("""
                IF OBJECT_ID(N'ServiceRequests', N'U') IS NULL
                BEGIN
                    CREATE TABLE [ServiceRequests] (
                        [Id] int NOT NULL IDENTITY CONSTRAINT [PK_ServiceRequests] PRIMARY KEY,
                        [Title] nvarchar(200) NOT NULL,
                        [Description] nvarchar(4000) NOT NULL,
                        [Status] int NOT NULL,
                        [ClientId] nvarchar(450) NOT NULL REFERENCES [AspNetUsers] ([Id]),
                        [CreatedAt] datetime2 NOT NULL
                    );
                    CREATE INDEX [IX_ServiceRequests_ClientId] ON [ServiceRequests] ([ClientId]);
                END;
                """);
        }
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable("ServiceRequests");
    }
}
