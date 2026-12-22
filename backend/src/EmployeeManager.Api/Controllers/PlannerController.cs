using System.Net.Http.Json;
using System.Text.Json;
using EmployeeManager.Application.Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManager.Api.Controllers;

/// <summary>
/// Forwards the AI planner conversation to the Python planner service (<c>ai/planner/api.py</c>) and returns its
/// response as is. The thread id is prefixed with the manager's employee id, so they only see their own conversations.
/// </summary>
[ApiController]
[Authorize(Policy = AuthorizationPolicies.ManagerOnly)]
[Route("api/planner/threads/{threadId:guid}")]
public class PlannerController(IHttpClientFactory httpClientFactory, IAuthService authService) : ControllerBase
{
    public const string HttpClientName = "Planner";

    [HttpGet]
    [ProducesResponseType<JsonElement>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status503ServiceUnavailable)]
    public Task<IActionResult> Get(Guid threadId, CancellationToken cancellationToken) =>
        ForwardAsync(threadId, "", null, cancellationToken);

    /// <summary>Sends a question or client requirements: <c>{ "message": "..." }</c>. Planning can take minutes.</summary>
    [HttpPost("messages")]
    [ProducesResponseType<JsonElement>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status503ServiceUnavailable)]
    public Task<IActionResult> Send(Guid threadId, JsonElement body, CancellationToken cancellationToken) =>
        ForwardAsync(threadId, "/messages", body, cancellationToken);

    /// <summary>Approves, revises or rejects the waiting plan: <c>{ "action": "approve", "feedback": "..." }</c>.</summary>
    [HttpPost("review")]
    [ProducesResponseType<JsonElement>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status503ServiceUnavailable)]
    public Task<IActionResult> Review(Guid threadId, JsonElement body, CancellationToken cancellationToken) =>
        ForwardAsync(threadId, "/review", body, cancellationToken);

    private async Task<IActionResult> ForwardAsync(Guid threadId, string path, JsonElement? body, CancellationToken cancellationToken)
    {
        if (await this.GetCurrentEmployeeIdAsync(authService, cancellationToken) is not { } employeeId)
        {
            return Unauthorized();
        }

        var client = httpClientFactory.CreateClient(HttpClientName);
        var url = $"threads/{employeeId}:{threadId}{path}";
        try
        {
            using var response = body is null
                ? await client.GetAsync(url, cancellationToken)
                : await client.PostAsJsonAsync(url, body, cancellationToken);

            return new ContentResult
            {
                Content = await response.Content.ReadAsStringAsync(cancellationToken),
                ContentType = "application/json",
                StatusCode = (int)response.StatusCode,
            };
        }
        catch (HttpRequestException)
        {
            return Problem(detail: "The AI planner isn't running.", statusCode: StatusCodes.Status503ServiceUnavailable);
        }
    }
}
