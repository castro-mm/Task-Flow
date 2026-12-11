using System.ComponentModel.DataAnnotations;

namespace TaskFlow.Application.DTOs.Examples;

public sealed record CreateTaskSampleRequest(
    [property: Required] string Title,
    Guid CategoryId);
