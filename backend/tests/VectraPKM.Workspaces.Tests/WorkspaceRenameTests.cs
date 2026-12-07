using VectraPKM.Workspaces.Application;
using VectraPKM.Workspaces.Domain.Entities;
using Xunit;

namespace VectraPKM.Workspaces.Tests;

public sealed class WorkspaceRenameTests
{
    /// <summary>Проверяет обрезку внешних пробелов и сохранение времени изменения в UTC.</summary>
    [Fact(DisplayName = "Переименование сохраняет название без внешних пробелов и время в UTC")]
    public void Rename_updates_name_and_timestamp()
    {
        var workspace = new Workspace(Guid.NewGuid(), "Исходное", DateTimeOffset.UtcNow);
        var changedAt = new DateTimeOffset(2026, 12, 7, 12, 0, 0, TimeSpan.FromHours(3));

        workspace.Rename("  Новое название  ", changedAt);

        Assert.Equal("Новое название", workspace.Name);
        Assert.Equal(changedAt.ToUniversalTime(), workspace.UpdatedAt);
        Assert.Equal(TimeSpan.Zero, workspace.UpdatedAt.Offset);
    }

    /// <summary>Null, пустая строка и пробелы не меняют название и дату пространства.</summary>
    /// <param name="name">Недопустимый вариант нового названия.</param>
    [Theory(DisplayName = "Пустое название отклоняется без изменения пространства")]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Rename_rejects_empty_name(string? name)
    {
        var workspace = new Workspace(Guid.NewGuid(), "Исходное", DateTimeOffset.UtcNow);
        var previousTimestamp = workspace.UpdatedAt;

        Assert.ThrowsAny<ArgumentException>(() => workspace.Rename(name!, DateTimeOffset.UtcNow));

        Assert.Equal("Исходное", workspace.Name);
        Assert.Equal(previousTimestamp, workspace.UpdatedAt);
    }

    /// <summary>Владелец получает обновлённое пространство, а сервис вызывает сохранение в хранилище.</summary>
    [Fact(DisplayName = "Владелец переименовывает пространство через сервис")]
    public async Task Owner_can_rename()
    {
        var workspace = new Workspace(Guid.NewGuid(), "Исходное", DateTimeOffset.UtcNow);
        var store = new WorkspaceStoreStub(workspace);
        var service = new WorkspaceService(store);

        var result = await service.RenameAsync(workspace.Id, workspace.OwnerId, "Новое", default);

        Assert.NotNull(result);
        Assert.Same(workspace, result);
        Assert.Equal("Новое", result.Name);
        Assert.True(store.SaveCalled);
    }

    /// <summary>Другой пользователь не получает пространство и не вызывает сохранение.</summary>
    [Fact(DisplayName = "Пользователь без права владельца не меняет пространство")]
    public async Task Non_owner_cannot_rename()
    {
        var workspace = new Workspace(Guid.NewGuid(), "Исходное", DateTimeOffset.UtcNow);
        var store = new WorkspaceStoreStub(workspace);
        var service = new WorkspaceService(store);

        var result = await service.RenameAsync(workspace.Id, Guid.NewGuid(), "Чужая правка", default);

        Assert.Null(result);
        Assert.False(store.SaveCalled);
        Assert.Equal("Исходное", workspace.Name);
    }

    /// <summary>Сервис не сообщает об успехе, если повторная проверка владельца при записи не прошла.</summary>
    [Fact(DisplayName = "Отказ хранилища при записи не возвращает успешный результат")]
    public async Task Failed_save_is_not_reported_as_success()
    {
        var workspace = new Workspace(Guid.NewGuid(), "Исходное", DateTimeOffset.UtcNow);
        var store = new WorkspaceStoreStub(workspace) { CanSave = false };
        var service = new WorkspaceService(store);

        var result = await service.RenameAsync(workspace.Id, workspace.OwnerId, "Новое", default);

        Assert.Null(result);
        Assert.True(store.SaveCalled);
    }

    private sealed class WorkspaceStoreStub(Workspace workspace) : IWorkspaceStore
    {
        public bool CanSave { get; init; } = true;
        public bool SaveCalled { get; private set; }

        public Task<Workspace?> FindByOwnerAsync(Guid id, Guid ownerId, CancellationToken cancellationToken)
            => Task.FromResult(id == workspace.Id && ownerId == workspace.OwnerId ? workspace : null);

        public Task<bool> SaveNameAsync(Workspace value, CancellationToken cancellationToken)
        {
            SaveCalled = true;
            return Task.FromResult(CanSave);
        }

        public Task AddAsync(Workspace value, CancellationToken cancellationToken)
            => throw new NotSupportedException();

        public Task<IReadOnlyList<WorkspaceSummary>> ListByUserAsync(Guid userId, CancellationToken cancellationToken)
            => throw new NotSupportedException();
    }
}
