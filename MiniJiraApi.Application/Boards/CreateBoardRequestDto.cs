using System.ComponentModel.DataAnnotations;

namespace MiniJiraApi.Application.Boards;

public sealed record CreateBoardRequestDto(
    [Required, MaxLength(200)]
    string Title,
    [MaxLength(1000)]
    string? Description);