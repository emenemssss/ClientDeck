using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace ClientDeck.Core.Migrations;

[DbContext(typeof(ApplicationDbContext))]
[Migration("20261207000100_AddClientDocuments")]
public class AddClientDocuments : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        // Development databases can already have this table from EnsureCreated.
        if (migrationBuilder.ActiveProvider == "Microsoft.EntityFrameworkCore.Sqlite")
        {
            migrationBuilder.Sql("""
                CREATE TABLE IF NOT EXISTS "ClientDocuments" (
                    "Id" INTEGER NOT NULL CONSTRAINT "PK_ClientDocuments" PRIMARY KEY AUTOINCREMENT,
                    "FileName" TEXT NOT NULL,
                    "StoredFilePath" TEXT NOT NULL,
                    "ContentType" TEXT NOT NULL,
                    "ClientId" TEXT NOT NULL REFERENCES "AspNetUsers" ("Id"),
                    "UploadedAt" TEXT NOT NULL
                );
                CREATE INDEX IF NOT EXISTS "IX_ClientDocuments_ClientId" ON "ClientDocuments" ("ClientId");
                """);
        }
        else
        {
            migrationBuilder.Sql("""
                IF OBJECT_ID(N'ClientDocuments', N'U') IS NULL
                BEGIN
                    CREATE TABLE [ClientDocuments] (
                        [Id] int NOT NULL IDENTITY CONSTRAINT [PK_ClientDocuments] PRIMARY KEY,
                        [FileName] nvarchar(255) NOT NULL,
                        [StoredFilePath] nvarchar(32) NOT NULL,
                        [ContentType] nvarchar(127) NOT NULL,
                        [ClientId] nvarchar(450) NOT NULL REFERENCES [AspNetUsers] ([Id]),
                        [UploadedAt] datetime2 NOT NULL
                    );
                    CREATE INDEX [IX_ClientDocuments_ClientId] ON [ClientDocuments] ([ClientId]);
                END;
                """);
        }
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable("ClientDocuments");
    }
}
