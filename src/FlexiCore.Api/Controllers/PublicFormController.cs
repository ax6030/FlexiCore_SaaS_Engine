using System.Text.Json;
using FlexiCore.Api.Hubs;
using FlexiCore.Application.Forms.Queries;
using FlexiCore.Application.Responses.Commands;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;

namespace FlexiCore.Api.Controllers;

[ApiController]
[Route("api/public")]
public class PublicFormController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly IHubContext<ResponseHub> _hub;

    public PublicFormController(IMediator mediator, IHubContext<ResponseHub> hub)
    {
        _mediator = mediator;
        _hub = hub;
    }

    private string TenantId => HttpContext.Items["TenantId"]?.ToString() ?? string.Empty;

    [HttpGet("forms/{formId}")]
    public async Task<IActionResult> GetPublicForm(string formId)
    {
        var form = await _mediator.Send(new GetFormByIdQuery(TenantId, formId));
        if (form is null || !form.IsPublished)
            return NotFound();
        return Ok(form);
    }

    [HttpPost("forms/{formId}/submit")]
    public async Task<IActionResult> Submit(string formId, [FromBody] SubmitRequest request)
    {
        var data = request.Data.ToDictionary(
            kvp => kvp.Key,
            kvp => ConvertJsonElement(kvp.Value));

        var ip = HttpContext.Connection.RemoteIpAddress?.ToString();
        var userAgent = Request.Headers.UserAgent.ToString();

        var response = await _mediator.Send(new SubmitResponseCommand(TenantId, formId, data, ip, userAgent));
        if (response is null)
            return BadRequest(new { error = "Form not found or not published." });

        await _hub.Clients.Group($"tenant_{TenantId}").SendAsync("NewResponse", response);

        return Ok(response);
    }

    private static object ConvertJsonElement(JsonElement element) => element.ValueKind switch
    {
        JsonValueKind.String => element.GetString()!,
        JsonValueKind.Number => element.TryGetInt64(out var l) ? (object)l : element.GetDouble(),
        JsonValueKind.True => true,
        JsonValueKind.False => false,
        JsonValueKind.Array => element.EnumerateArray().Select(ConvertJsonElement).ToList<object>(),
        _ => element.GetRawText()
    };
}

public record SubmitRequest(Dictionary<string, JsonElement> Data);
