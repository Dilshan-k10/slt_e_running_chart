using ERunningChart.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace ERunningChart.Api.Controllers;

[ApiController]
[Route("api/me")]
public class CurrentUserController(CurrentUserService users) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Get(CancellationToken cancellationToken)
    {
        var user = await users.GetAsync(HttpContext, cancellationToken);
        return user is null ? Unauthorized() : Ok(user);
    }
}
