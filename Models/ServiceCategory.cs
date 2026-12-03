using System.ComponentModel.DataAnnotations;

namespace Cifrofoto.Coursework.Models;

public class ServiceCategory
{
    public int Id { get; set; }

    [MaxLength(120)]
    public string Name { get; set; } = "";
}
