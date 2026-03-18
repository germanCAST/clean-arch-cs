using System;
using YugiOH.Application.Interfaces;
using YuGiOh.Application.DTOs;
using YuGiOh.Domain.Interfaces;


namespace YuGiOh.Application.Services;

public class CardService(ICardRepository _iCardRepository) : ICardService
{
    public async Task<IEnumerable<CardDto>> GetAllAsync() 
    {
        var cards = await _iCardRepository.GetAllAsync();
        return cards.Select(card => new CardDto
        {
            Id = card.Id,
            Name = card.Name,
            TypeOf = card.TypeOf,
            Description = card.Description,
            Race = card.Race,
            ArcheType = card.ArcheType,
            Attack = card.Attack,
            Defense = card.Defense,
            Level = card.Level,
            ImageUrl = card.ImageUrl
        });
    }

    public async Task<CardDto?> GetByIdAsync(int id)
    {
        var card = await _iCardRepository.GetByIdAsync(id);
        if (card == null)
            return null;
        return new CardDto
        {
            Id = card.Id,
            Name = card.Name,
            TypeOf = card.TypeOf,
            Description = card.Description,
            Race = card.Race,
            ArcheType = card.ArcheType,
            Attack = card.Attack,
            Defense = card.Defense,
            Level = card.Level,
            ImageUrl = card.ImageUrl
        }; 
    }

    public async Task<IEnumerable<CardDto>> SearchByNameAsync(string name)
    {
        var cards = await _iCardRepository.SearchByNameAsync(name);
        return cards.Select(card => new CardDto
    {
        Id = card.Id,
        Name = card.Name,
        TypeOf = card.TypeOf,
        Description = card.Description,
        Race = card.Race,
        ArcheType = card.ArcheType,
        Attack = card.Attack,
        Defense = card.Defense,
        Level = card.Level,
        ImageUrl = card.ImageUrl
    });
    }
}
