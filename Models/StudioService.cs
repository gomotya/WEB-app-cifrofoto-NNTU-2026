using System.ComponentModel.DataAnnotations;

namespace Cifrofoto.Coursework.Models;

public class StudioService
{
    public int Id { get; set; }

    [MaxLength(120)]
    public string Name { get; set; } = "";

    public int ServiceCategoryId { get; set; }
    public ServiceCategory? Category { get; set; }

    public int PrintFormatId { get; set; }
    public PrintFormat? PrintFormat { get; set; }

    public int PriceKopecks { get; set; }
    public bool Active { get; set; } = true;
}
