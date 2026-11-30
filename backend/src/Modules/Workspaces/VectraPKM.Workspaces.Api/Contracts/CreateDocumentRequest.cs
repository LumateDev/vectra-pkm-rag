using System.ComponentModel.DataAnnotations;
using VectraPKM.Workspaces.Domain.Enums;

namespace VectraPKM.Workspaces.Api.Contracts;

/// <summary>Новый документ. Для корня задаётся видимость, для потомка — родитель.</summary>
/// <param name="Title">Заголовок.</param>
/// <param name="Markdown">Markdown-текст.</param>
/// <param name="ParentDocumentId">Родитель в том же пространстве.</param>
/// <param name="Visibility">Видимость корня. Для потомка отсутствует.</param>
public sealed record CreateDocumentRequest(
    [Required(ErrorMessage = "Укажите заголовок документа.")] string Title,
    [Required(AllowEmptyStrings = true)] string Markdown,
    Guid? ParentDocumentId,
    DocumentVisibility? Visibility) : IValidatableObject
{
    /// <inheritdoc />
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (ParentDocumentId == Guid.Empty)
            yield return new ValidationResult("Укажите корректный идентификатор родителя.", [nameof(ParentDocumentId)]);
        if (ParentDocumentId.HasValue == Visibility.HasValue)
            yield return new ValidationResult("Для корня укажите видимость, для дочернего документа — только родителя.", [nameof(Visibility)]);
        if (Visibility.HasValue && !Enum.IsDefined(Visibility.Value))
            yield return new ValidationResult("Недопустимая видимость.", [nameof(Visibility)]);
    }
}
