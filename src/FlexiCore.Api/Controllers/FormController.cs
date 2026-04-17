using FlexiCore.Application.Forms.Commands;
using FlexiCore.Application.Forms.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FlexiCore.Api.Controllers;

[ApiController]
[Route("api/forms")]
[Authorize]
public class FormController : ControllerBase
{
    private readonly IMediator _mediator;

    public FormController(IMediator mediator) => _mediator = mediator;

    private string TenantId => HttpContext.Items["TenantId"]?.ToString() ?? string.Empty;

    [HttpGet]
    public async Task<IActionResult> GetAll() =>
        Ok(await _mediator.Send(new GetFormsQuery(TenantId)));

    [HttpGet("{formId}")]
    public async Task<IActionResult> GetById(string formId)
    {
        var form = await _mediator.Send(new GetFormByIdQuery(TenantId, formId));
        return form is null ? NotFound() : Ok(form);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] FormUpsertRequest request)
    {
        var form = await _mediator.Send(new CreateFormCommand(TenantId, request.Name, request.Description, request.Fields));
        return CreatedAtAction(nameof(GetById), new { formId = form.Id }, form);
    }

    [HttpPut("{formId}")]
    public async Task<IActionResult> Update(string formId, [FromBody] FormUpsertRequest request)
    {
        var form = await _mediator.Send(new UpdateFormCommand(TenantId, formId, request.Name, request.Description, request.Fields));
        return form is null ? NotFound() : Ok(form);
    }

    [HttpDelete("{formId}")]
    public async Task<IActionResult> Delete(string formId)
    {
        var deleted = await _mediator.Send(new DeleteFormCommand(TenantId, formId));
        return deleted ? NoContent() : NotFound();
    }

    [HttpPost("{formId}/publish")]
    public async Task<IActionResult> Publish(string formId, [FromBody] PublishRequest request)
    {
        var form = await _mediator.Send(new PublishFormCommand(TenantId, formId, request.IsPublished));
        return form is null ? NotFound() : Ok(form);
    }
}

public record FormUpsertRequest(string Name, string? Description, List<FieldDto> Fields);
public record PublishRequest(bool IsPublished);
