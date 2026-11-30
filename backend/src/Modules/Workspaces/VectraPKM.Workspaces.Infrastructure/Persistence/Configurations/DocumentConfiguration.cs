using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VectraPKM.Workspaces.Domain.Entities;
using VectraPKM.Workspaces.Domain.Enums;

namespace VectraPKM.Workspaces.Infrastructure.Persistence.Configurations;

/// <summary>Хранение документов, вложенности и видимости корневых документов.</summary>
internal sealed class DocumentConfiguration : IEntityTypeConfiguration<Document>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<Document> builder)
    {
        builder.ToTable("Documents", table =>
        {
            table.HasCheckConstraint("CK_Documents_Visibility",
                $"""
                ("ParentDocumentId" IS NULL AND "Visibility" IS NOT NULL
                    AND "Visibility" IN ({(int)DocumentVisibility.Private}, {(int)DocumentVisibility.Public}))
                OR ("ParentDocumentId" IS NOT NULL AND "Visibility" IS NULL)
                """);
            table.HasCheckConstraint("CK_Documents_Parent",
                """
                "ParentDocumentId" IS NULL OR "ParentDocumentId" <> "Id"
                """);
        });
        builder.HasKey(document => document.Id);
        builder.Property(document => document.Id).ValueGeneratedNever();
        builder.Property(document => document.Title).IsRequired();
        builder.Property(document => document.Markdown).IsRequired();

        builder.HasOne<Workspace>()
            .WithMany()
            .HasForeignKey(document => document.WorkspaceId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<WorkspaceUser>()
            .WithMany()
            .HasForeignKey(document => document.CreatorId)
            .OnDelete(DeleteBehavior.Restrict);

        // Составной ключ запрещает ссылку на родителя из другого пространства.
        builder.HasAlternateKey(document => new { document.WorkspaceId, document.Id });
        builder.HasOne<Document>()
            .WithMany()
            .HasForeignKey(document => new { document.WorkspaceId, document.ParentDocumentId })
            .HasPrincipalKey(document => new { document.WorkspaceId, document.Id })
            .OnDelete(DeleteBehavior.Restrict);
    }
}
