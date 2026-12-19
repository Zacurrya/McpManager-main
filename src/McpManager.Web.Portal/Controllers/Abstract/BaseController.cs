using McpManager.Core.Data.Models.Identity;
using McpManager.Core.Repositories;
using McpManager.Core.Repositories.ApiKeys;
using McpManager.Core.Repositories.Identity;
using McpManager.Core.Repositories.Mcp;
using McpManager.Core.Repositories.Notifications;
using McpManager.Web.Portal.Extensions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace McpManager.Web.Portal.Controllers.Abstract;

[Route("{controller=Home}/{action=Index}")]
public abstract class BaseController : Controller
{
    protected async Task<User> GetAuthenticatedUser()
    {
        var userRepository = HttpContext.RequestServices.GetRequiredService<UserRepository>();
        var userId = User.GetUserId();
        var user = userId == Guid.Empty ? null : await userRepository.Get(userId);
        return user ?? await userRepository.GetAll().FirstOrDefaultAsync(u => u.IsActive);
    }

    protected Guid GetAuthenticatedUserId()
    {
        return User.GetUserId();
    }
}
