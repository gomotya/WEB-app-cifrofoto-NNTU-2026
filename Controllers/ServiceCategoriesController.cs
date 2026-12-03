using Cifrofoto.Coursework.Persistence;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Cifrofoto.Coursework.Controllers;

[Authorize]
public class ServiceCategoriesController(StudioDb db) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var categories = await db.ServiceCategories.AsNoTracking()
            .OrderBy(category => category.Name)
            .ToListAsync(cancellationToken);

        return View(categories);
    }
}
