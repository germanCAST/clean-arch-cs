using YugiOH.Infrastructure.Http;
using YuGiOh.Domain.Entities;
using YuGiOh.Domain.Interfaces;

namespace YugiOH.Infrastructure.Repositories;

public class CardRepository(YgoApiClient _apiClient) : ICardRepository
{


    public async Task<IEnumerable<Card>> GetAllAsync()
    {
        var cards = await _apiClient.GetAllCardsAsync();

        return cards.Select(card => new Card
        {
            Id = card.Id,
            Name = card.Name,
            TypeOf = card.Type,
            Description = card.Desc,
            Race = card.Race,
            ArcheType = card.Archetype,
            Attack = card.Atk,
            Defense = card.Def,
            Level = card.Level,
           ImageUrl = card.Card_Images.FirstOrDefault()?.Image_Url ?? string.Empty
        });
    }

    public async Task<Card?> GetByIdAsync(int id)
    {
        var card = await _apiClient.GetCardByIdAsync(id);

        if (card is null) return null;

        return new Card
        {
            Id = card.Id,
            Name = card.Name,
            TypeOf = card.Type,
            Description = card.Desc,
            Race = card.Race,
            ArcheType = card.Archetype,
            Attack = card.Atk,
            Defense = card.Def,
            Level = card.Level,
            ImageUrl = card.Card_Images.FirstOrDefault()?.Image_Url ?? string.Empty
        };
    }

    public async Task<IEnumerable<Card>> SearchByNameAsync(string name)
{
    var cards = await _apiClient.SearchByNameAsync(name);

    return cards.Select(card => new Card
    {
        Id = card.Id,
        Name = card.Name,
        TypeOf = card.Type,
        Description = card.Desc,
        Race = card.Race,
        ArcheType = card.Archetype,
        Attack = card.Atk,
        Defense = card.Def,
        Level = card.Level,
        ImageUrl = card.Card_Images.FirstOrDefault()?.Image_Url ?? string.Empty
    });
}
}