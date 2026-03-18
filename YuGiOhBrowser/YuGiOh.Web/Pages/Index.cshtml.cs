using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using YugiOH.Application.Interfaces;
using YuGiOh.Application.DTOs;

namespace YugiOH.Web.Pages;

public class IndexModel : PageModel
{
    private readonly ICardService _cardService;

    public IndexModel(ICardService cardService)
    {
        _cardService = cardService;
    }

    [BindProperty(SupportsGet = true)]
    public string? SearchTerm { get; set; }

    [BindProperty(SupportsGet = true)]
    public int CurrentPage { get; set; } = 1;

    public const int PageSize = 10;

    public IEnumerable<CardDto> Cards { get; set; } = [];
    public int TotalPages { get; set; }

    public async Task OnGetAsync()
    {
        var results = string.IsNullOrWhiteSpace(SearchTerm)
            ? await _cardService.GetAllAsync()
            : await _cardService.SearchByNameAsync(SearchTerm);

        var list = results.ToList();
        TotalPages = (int)Math.Ceiling(list.Count / (double)PageSize);
        Cards = list.Skip((CurrentPage - 1) * PageSize).Take(PageSize);
    }
}