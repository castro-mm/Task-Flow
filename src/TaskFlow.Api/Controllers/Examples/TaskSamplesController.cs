using Microsoft.AspNetCore.Mvc;
using TaskFlow.Application.DTOs.Examples;
using TaskFlow.Application.Services.Examples;

namespace TaskFlow.Api.Controllers.Examples;

[NonController]
[ApiController]
[Route("api/samples/tasks")]
public sealed class TaskSamplesController(TaskSampleService taskService) : ControllerBase
{
    [HttpPost]
    [ProducesResponseType<TaskSampleResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TaskSampleResponse>> Create(
        CreateTaskSampleRequest request,
        CancellationToken cancellationToken)
    {
        if (request.CategoryId == Guid.Empty)
        {
            ModelState.AddModelError(nameof(request.CategoryId), "A category is required.");
        }

        if (string.IsNullOrWhiteSpace(request.Title))
        {
            ModelState.AddModelError(nameof(request.Title), "A title is required.");
        }

        if (!ModelState.IsValid)
        {
            return ValidationProblem(ModelState);
        }

        try
        {
            var response = await taskService.CreateAsync(request, cancellationToken);
            return StatusCode(StatusCodes.Status201Created, response);
        }
        catch (CategorySampleNotFoundException)
        {
            return NotFound();
        }
    }
}
