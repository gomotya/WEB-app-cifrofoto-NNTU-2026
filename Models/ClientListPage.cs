namespace Cifrofoto.Coursework.Models;

public sealed record ClientListPage(
    IReadOnlyList<Client> Clients,
    string? Search,
    int PageNumber,
    int TotalPages);
