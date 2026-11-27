using Cifrofoto.Coursework.Persistence;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Cifrofoto.Coursework.Controllers;

[Authorize]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public class ClientsController(StudioDb db) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var clients = await db.Clients.AsNoTracking()
            .OrderBy(client => client.Name)
            .ThenBy(client => client.Id)
            .ToListAsync(cancellationToken);

        return View(clients);
    }
}
