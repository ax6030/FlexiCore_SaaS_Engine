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

    [HttpGet("responses/{respId}")]
    public async Task<IActionResult> GetById(string respId)
    {
        var response = await _mediator.Send(new GetResponseByIdQuery(TenantId, respId));
        return response is null ? NotFound() : Ok(response);
    }
}
