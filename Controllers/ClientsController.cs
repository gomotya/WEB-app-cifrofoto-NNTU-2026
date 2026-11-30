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

        db.Clients.Add(client);
        return await SaveClient(client, cancellationToken);
    }

    [HttpGet]
    public async Task<IActionResult> Edit([FromRoute] int id, CancellationToken cancellationToken)
    {
        var client = await db.Clients.FindAsync([id], cancellationToken);
        return client is null ? NotFound() : View(client);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        [FromRoute] int id,
        [Bind(nameof(Client.Name), nameof(Client.Phone), nameof(Client.Email))] Client input,
        CancellationToken cancellationToken)
    {
        var client = await db.Clients.FindAsync([id], cancellationToken);
        if (client is null)
            return NotFound();

        if (!ModelState.IsValid)
            return View(client);

        client.Name = input.Name;
        client.Phone = input.Phone;
        client.Email = input.Email;
        return await SaveClient(client, cancellationToken);
    }

    private async Task<IActionResult> SaveClient(Client client, CancellationToken cancellationToken)
    {
        client.Name = client.Name.Trim();
        client.Phone = client.Phone.Trim();
        client.Email = client.Email?.Trim();

        try
        {
            await db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException)
        {
            return NotFound();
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
