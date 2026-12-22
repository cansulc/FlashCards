using FlashCards.Models;
using SQLite;

namespace FlashCards.Services;

public class SqliteCardRepository : ICardRepository
{
    private readonly string _databasePath;
    private SQLiteAsyncConnection? _connection;

    public SqliteCardRepository(string databasePath)
    {
        _databasePath = databasePath;
    }

    private async Task<SQLiteAsyncConnection> ConnectAsync()
    {
        if (_connection is not null) return _connection;

        var connection = new SQLiteAsyncConnection(_databasePath);
        await connection.CreateTableAsync<Card>();

        _connection = connection;
        return _connection;
    }

    public async Task<List<Card>> GetAllAsync()
    {
        var db = await ConnectAsync();
        return await db.Table<Card>().OrderBy(c => c.Question).ToListAsync();
    }

    public async Task SaveAsync(Card card)
    {
        var db = await ConnectAsync();

        if (card.Id == 0) await db.InsertAsync(card);
        else await db.UpdateAsync(card);
    }

    public async Task DeleteAsync(Card card)
    {
        var db = await ConnectAsync();
        await db.DeleteAsync(card);
    }
}