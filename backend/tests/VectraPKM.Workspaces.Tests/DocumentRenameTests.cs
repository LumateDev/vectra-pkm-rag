using VectraPKM.Workspaces.Application;
using VectraPKM.Workspaces.Domain.Entities;
using VectraPKM.Workspaces.Domain.Enums;
using Xunit;

namespace VectraPKM.Workspaces.Tests;

public sealed class DocumentRenameTests
{
    /// <summary>Редактор и пользователь с полным доступом меняют заголовок без изменения Markdown.</summary>
    /// <param name="level">Уровень доступа, допускающий переименование.</param>
    [Theory(DisplayName = "Редактор переименовывает документ, сохраняя Markdown")]
    [InlineData(DocumentAccessLevel.CanEdit)]
    [InlineData(DocumentAccessLevel.FullAccess)]
    public async Task Editor_can_rename(DocumentAccessLevel level)
    {
        var store = new DocumentStoreStub(level);
        var result = await new DocumentService(store).RenameAsync(store.Document.Id, Guid.NewGuid(), "  Новое  ", default);

        Assert.NotNull(result);
        Assert.Equal("Новое", result.Title);
        Assert.Equal("# Исходный текст", store.Document.Markdown);
        Assert.True(store.TitleSaved);
    }

    /// <summary>Права чтения и комментирования не позволяют менять название или вызывать запись.</summary>
    /// <param name="level">Уровень доступа без права редактирования.</param>
    [Theory(DisplayName = "Читатель и комментатор не могут переименовать документ")]
    [InlineData(DocumentAccessLevel.CanView)]
    [InlineData(DocumentAccessLevel.CanComment)]
    public async Task Reader_cannot_rename(DocumentAccessLevel level)
    {
        var store = new DocumentStoreStub(level);
        var result = await new DocumentService(store).RenameAsync(store.Document.Id, Guid.NewGuid(), "Новое", default);

        Assert.Null(result);
        Assert.False(store.TitleSaved);
        Assert.Equal("Исходное", store.Document.Title);
    }

    /// <summary>Пустые варианты названия отклоняются до сохранения, исходный заголовок сохраняется.</summary>
    /// <param name="title">Недопустимый вариант заголовка.</param>
    [Theory(DisplayName = "Пустое название документа отклоняется")]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public async Task Empty_title_is_rejected(string? title)
    {
        var store = new DocumentStoreStub(DocumentAccessLevel.FullAccess);
        await Assert.ThrowsAnyAsync<ArgumentException>(() =>
            new DocumentService(store).RenameAsync(store.Document.Id, Guid.NewGuid(), title!, default));

        Assert.False(store.TitleSaved);
        Assert.Equal("Исходное", store.Document.Title);
    }

    /// <summary>Отсутствующий документ не даёт успешного результата и не вызывает запись.</summary>
    [Fact(DisplayName = "Недоступный документ нельзя переименовать")]
    public async Task Missing_document_returns_null()
    {
        var store = new DocumentStoreStub(DocumentAccessLevel.FullAccess);
        Assert.Null(await new DocumentService(store).RenameAsync(Guid.NewGuid(), Guid.NewGuid(), "Новое", default));
        Assert.False(store.TitleSaved);
    }

    /// <summary>Удаление документа перед записью не выдаётся за успешное переименование.</summary>
    [Fact(DisplayName = "Отказ записи названия возвращает отсутствие результата")]
    public async Task Failed_save_returns_null()
    {
        var store = new DocumentStoreStub(DocumentAccessLevel.FullAccess) { CanSave = false };
        Assert.Null(await new DocumentService(store).RenameAsync(store.Document.Id, Guid.NewGuid(), "Новое", default));
    }

    private sealed class DocumentStoreStub(DocumentAccessLevel level) : IDocumentStore
    {
        public Document Document { get; } = new(Guid.NewGuid(), Guid.NewGuid(), null,
            DocumentVisibility.Private, "Исходное", "# Исходный текст", DateTimeOffset.UtcNow);
        public bool TitleSaved { get; private set; }
        public bool CanSave { get; init; } = true;

        public Task<DocumentAccess?> FindAsync(Guid id, Guid userId, CancellationToken cancellationToken)
            => Task.FromResult(id == Document.Id ? new DocumentAccess(Document,
                new DocumentSummary(Document.Id, Document.WorkspaceId, Document.CreatorId, null, Document.Id,
                    Document.Title, DocumentVisibility.Private, level, Document.CreatedAt, Document.UpdatedAt)) : null);

        public Task<bool> SaveTitleAsync(Document document, CancellationToken cancellationToken)
        {
            TitleSaved = true;
            return Task.FromResult(CanSave);
        }

        public Task<bool> IsWorkspaceMemberAsync(Guid workspaceId, Guid userId, CancellationToken cancellationToken) => throw new NotSupportedException();
        public Task<IReadOnlyList<DocumentSummary>> ListAsync(Guid workspaceId, Guid userId, CancellationToken cancellationToken) => throw new NotSupportedException();
        public Task AddAsync(Document document, CancellationToken cancellationToken) => throw new NotSupportedException();
        public Task SaveAsync(Document document, CancellationToken cancellationToken) => throw new NotSupportedException();
        public Task<Guid?> FindUserAsync(string login, CancellationToken cancellationToken) => throw new NotSupportedException();
        public Task GrantAsync(Guid documentId, Guid userId, DocumentAccessLevel accessLevel, CancellationToken cancellationToken) => throw new NotSupportedException();
    }
}
