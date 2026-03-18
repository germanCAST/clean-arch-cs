using System;
using YuGiOh.Domain.Entities;

namespace YuGiOh.Domain.Interfaces;

public interface ICardRepository
{
    Task<IEnumerable<Card>> GetAllAsync();
    Task<Card?> GetByIdAsync(int id);
    Task<IEnumerable<Card>> SearchByNameAsync(string name);

}
