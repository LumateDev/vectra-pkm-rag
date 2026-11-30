using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VectraPKM.Workspaces.Domain.Entities;
using VectraPKM.Workspaces.Domain.Enums;

namespace VectraPKM.Workspaces.Infrastructure.Persistence.Configurations;

/// <summary>Хранение приглашений в документы, включая пользователей вне пространства.</summary>
internal sealed class DocumentMemberConfiguration : IEntityTypeConfiguration<DocumentMember>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<DocumentMember> builder)
    {
        builder.ToTable("DocumentMembers", table =>
            table.HasCheckConstraint("CK_DocumentMembers_AccessLevel",
                $"""
                "AccessLevel" IN ({(int)DocumentAccessLevel.CanView}, {(int)DocumentAccessLevel.CanComment},
                    {(int)DocumentAccessLevel.CanEdit}, {(int)DocumentAccessLevel.FullAccess})
                """));
        builder.HasKey(member => new { member.DocumentId, member.UserId });
        builder.HasIndex(member => member.UserId);

        builder.HasOne<Document>()
            .WithMany()
            .HasForeignKey(member => member.DocumentId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne<WorkspaceUser>()
            .WithMany()
            .HasForeignKey(member => member.UserId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
