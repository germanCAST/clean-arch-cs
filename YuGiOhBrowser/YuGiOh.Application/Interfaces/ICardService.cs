using YuGiOh.Application.DTOs;

namespace YugiOH.Application.Interfaces;

public interface ICardService
{
    Task<IEnumerable<CardDto>> GetAllAsync();
    Task<CardDto?> GetByIdAsync(int id);

    Task<IEnumerable<CardDto>> SearchByNameAsync(string name);
}
