using FlexiCore.Application.Responses.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FlexiCore.Api.Controllers;

[ApiController]
[Route("api")]
[Authorize]
public class ResponseController : ControllerBase
{
    private readonly IMediator _mediator;

    public ResponseController(IMediator mediator) => _mediator = mediator;

    private string TenantId => HttpContext.Items["TenantId"]?.ToString() ?? string.Empty;

    [HttpGet("forms/{formId}/responses")]
    public async Task<IActionResult> GetByForm(string formId) =>
        Ok(await _mediator.Send(new GetFormResponsesQuery(TenantId, formId)));

    [HttpGet("forms/{formId}/responses/search")]
    public async Task<IActionResult> Search(string formId, [FromQuery] string field, [FromQuery] string value)
    {
        if (string.IsNullOrWhiteSpace(field) || string.IsNullOrWhiteSpace(value))
            return BadRequest("Query params 'field' and 'value' are required.");
        var results = await _mediator.Send(new SearchResponsesQuery(TenantId, formId, field, value));
        return Ok(results);
    }

    [HttpGet("responses/{respId}")]
    public async Task<IActionResult> GetById(string respId)
    {
        var response = await _mediator.Send(new GetResponseByIdQuery(TenantId, respId));
        return response is null ? NotFound() : Ok(response);
    }
}
