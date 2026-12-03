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
    private const int ClientsPerPage = 20;

    [HttpGet]
    public async Task<IActionResult> Index(string? q, int? pageNumber, CancellationToken cancellationToken)
    {
        var term = q?.Trim();
        var query = db.Clients.AsNoTracking();
        if (!string.IsNullOrEmpty(term))
        {
            var connection = (SqliteConnection)db.Database.GetDbConnection();
            connection.CreateFunction<string, string, bool>("contains_name",
                (name, fragment) => name.Contains(fragment, StringComparison.OrdinalIgnoreCase),
                isDeterministic: true);
            connection.CreateFunction<string, string>("phone_search_key", PhoneNumber.SearchKey, isDeterministic: true);
            var phoneTerm = PhoneNumber.SearchKey(term);
            query = db.Clients.FromSqlInterpolated(
                $"SELECT * FROM Clients WHERE contains_name(Name, {term}) OR instr(Phone, {term}) > 0 OR ({phoneTerm} <> '' AND instr(phone_search_key(Phone), {phoneTerm}) > 0)")
                .AsNoTracking();
        }

        var totalClients = await query.CountAsync(cancellationToken);
        var totalPages = Math.Max(1, (int)Math.Ceiling(totalClients / (double)ClientsPerPage));
        var currentPage = Math.Clamp(pageNumber ?? 1, 1, totalPages);
        var clients = await query
            .OrderBy(client => client.Name)
            .ThenBy(client => client.Id)
            .Skip((currentPage - 1) * ClientsPerPage)
            .Take(ClientsPerPage)
            .ToListAsync(cancellationToken);

        return View(new ClientListPage(clients, term, currentPage, totalPages));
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
        client.Phone = PhoneNumber.Normalize(client.Phone);
        client.Email = client.Email?.Trim();

        var connection = (SqliteConnection)db.Database.GetDbConnection();
        connection.CreateFunction<string, string>("normalize_phone", PhoneNumber.Normalize, isDeterministic: true);
        var duplicate = await db.Clients.FromSqlInterpolated(
            $"SELECT * FROM Clients WHERE Id <> {client.Id} AND normalize_phone(Phone) = {client.Phone}")
            .AnyAsync(cancellationToken);
        if (duplicate)
            return DuplicatePhone(client);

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
            return DuplicatePhone(client);
        }

        return RedirectToAction(nameof(Index));
    }

    private IActionResult DuplicatePhone(Client client)
    {
        ModelState.AddModelError(nameof(Client.Phone), "Клиент с таким телефоном уже есть.");
        return View(client);
    }
}
