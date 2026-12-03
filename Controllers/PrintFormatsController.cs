using Cifrofoto.Coursework.Persistence;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Cifrofoto.Coursework.Controllers;

[Authorize]
public class PrintFormatsController(StudioDb db) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var formats = await db.PrintFormats.AsNoTracking()
            .OrderBy(format => format.WidthMm)
            .ThenBy(format => format.HeightMm)
            .ToListAsync(cancellationToken);

        return View(formats);
    }
}
