using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VectraPKM.Workspaces.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class ReplaceProjectsAndNotes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Workspaces",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    OwnerId = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "text", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Workspaces", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Workspaces_AspNetUsers_OwnerId",
                        column: x => x.OwnerId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Documents",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    WorkspaceId = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatorId = table.Column<Guid>(type: "uuid", nullable: false),
                    ParentDocumentId = table.Column<Guid>(type: "uuid", nullable: true),
                    Visibility = table.Column<int>(type: "integer", nullable: true),
                    Title = table.Column<string>(type: "text", nullable: false),
                    Markdown = table.Column<string>(type: "text", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Documents", x => x.Id);
                    table.UniqueConstraint("AK_Documents_WorkspaceId_Id", x => new { x.WorkspaceId, x.Id });
                    table.CheckConstraint("CK_Documents_Parent", "\"ParentDocumentId\" IS NULL OR \"ParentDocumentId\" <> \"Id\"");
                    table.CheckConstraint("CK_Documents_Visibility", "(\"ParentDocumentId\" IS NULL AND \"Visibility\" IS NOT NULL\r\n    AND \"Visibility\" IN (0, 1))\r\nOR (\"ParentDocumentId\" IS NOT NULL AND \"Visibility\" IS NULL)");
                    table.ForeignKey(
                        name: "FK_Documents_AspNetUsers_CreatorId",
                        column: x => x.CreatorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Documents_Documents_WorkspaceId_ParentDocumentId",
                        columns: x => new { x.WorkspaceId, x.ParentDocumentId },
                        principalTable: "Documents",
                        principalColumns: new[] { "WorkspaceId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Documents_Workspaces_WorkspaceId",
                        column: x => x.WorkspaceId,
                        principalTable: "Workspaces",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "WorkspaceMembers",
                columns: table => new
                {
                    WorkspaceId = table.Column<Guid>(type: "uuid", nullable: false),
                    UserId = table.Column<Guid>(type: "uuid", nullable: false),
                    JoinedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WorkspaceMembers", x => new { x.WorkspaceId, x.UserId });
                    table.ForeignKey(
                        name: "FK_WorkspaceMembers_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WorkspaceMembers_Workspaces_WorkspaceId",
                        column: x => x.WorkspaceId,
                        principalTable: "Workspaces",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "DocumentMembers",
                columns: table => new
                {
                    DocumentId = table.Column<Guid>(type: "uuid", nullable: false),
                    UserId = table.Column<Guid>(type: "uuid", nullable: false),
                    AccessLevel = table.Column<int>(type: "integer", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DocumentMembers", x => new { x.DocumentId, x.UserId });
                    table.CheckConstraint("CK_DocumentMembers_AccessLevel", "\"AccessLevel\" IN (0, 1,\r\n    2, 3)");
                    table.ForeignKey(
                        name: "FK_DocumentMembers_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DocumentMembers_Documents_DocumentId",
                        column: x => x.DocumentId,
                        principalTable: "Documents",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_DocumentMembers_UserId",
                table: "DocumentMembers",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Documents_CreatorId",
                table: "Documents",
                column: "CreatorId");

            migrationBuilder.CreateIndex(
                name: "IX_Documents_WorkspaceId_ParentDocumentId",
                table: "Documents",
                columns: new[] { "WorkspaceId", "ParentDocumentId" });

            migrationBuilder.CreateIndex(
                name: "IX_WorkspaceMembers_UserId",
                table: "WorkspaceMembers",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Workspaces_OwnerId",
                table: "Workspaces",
                column: "OwnerId");

            // Идентификаторы документов сохраняются, существующие ссылки можно сопоставить по Id.
            migrationBuilder.Sql("""
                INSERT INTO "Workspaces" ("Id", "OwnerId", "Name", "CreatedAt", "UpdatedAt")
                SELECT md5('workspace:' || u."Id"::text)::uuid, u."Id", 'Личное пространство', now(), now()
                FROM "AspNetUsers" u;

                INSERT INTO "Documents" ("Id", "WorkspaceId", "CreatorId", "ParentDocumentId", "Visibility", "Title", "Markdown", "CreatedAt", "UpdatedAt")
                SELECT p."Id", w."Id", p."OwnerId", NULL, 0, p."Name", '', p."CreatedAt", p."UpdatedAt"
                FROM "Projects" p JOIN "Workspaces" w ON w."OwnerId" = p."OwnerId";

                INSERT INTO "Documents" ("Id", "WorkspaceId", "CreatorId", "ParentDocumentId", "Visibility", "Title", "Markdown", "CreatedAt", "UpdatedAt")
                SELECT n."Id", d."WorkspaceId", d."CreatorId", n."ProjectId", NULL, n."Title", n."Markdown", n."CreatedAt", n."UpdatedAt"
                FROM "Notes" n JOIN "Documents" d ON d."Id" = n."ProjectId";
                """);
            migrationBuilder.DropTable(name: "Notes");
            migrationBuilder.DropTable(name: "Projects");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            throw new NotSupportedException(
                "Обратный перенос документов произвольной вложенности в Projects/Notes не поддерживается. Используйте резервную копию до перехода.");
        }
    }
}
