using Cifrofoto.Coursework.Models;
using Cifrofoto.Coursework.Persistence;
using Microsoft.Data.Sqlite;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Cifrofoto.Coursework.Controllers;

[Authorize]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public class ClientsController(StudioDb db) : Controller
{
    private const int SqliteUniqueConstraintError = 2067;

    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var clients = await db.Clients.AsNoTracking()
            .OrderBy(client => client.Name)
            .ThenBy(client => client.Id)
            .ToListAsync(cancellationToken);

        return View(clients);
    }

    [HttpGet]
    public IActionResult Create() => View(new Client());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        [Bind(nameof(Client.Name), nameof(Client.Phone), nameof(Client.Email))] Client client,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
            return View(client);

        client.Name = client.Name.Trim();
        client.Phone = client.Phone.Trim();
        client.Email = client.Email?.Trim();
        db.Clients.Add(client);

        try
        {
            await db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException exception) when (
            exception.InnerException is SqliteException { SqliteExtendedErrorCode: SqliteUniqueConstraintError })
        {
            ModelState.AddModelError(nameof(Client.Phone), "Клиент с таким телефоном уже есть.");
            return View(client);
        }

        return RedirectToAction(nameof(Index));
    }
}
