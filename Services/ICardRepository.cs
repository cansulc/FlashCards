using FlashCards.Models;

namespace FlashCards.Services;

public interface ICardRepository
{
    Task<List<Card>> GetAllAsync();
    Task SaveAsync(Card card);
    Task DeleteAsync(Card card);
}