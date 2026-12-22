using SQLite;

namespace FlashCards.Models;

[Table("cards")]
public class Card
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [NotNull, MaxLength(100)]
    public string Question { get; set; } = "";

    [NotNull, MaxLength(100)]
    public string Answer { get; set; } = "";

    public bool IsLearned { get; set; }

    public bool IsCorrect(string userAnswer)
    {
        return string.Equals(userAnswer.Trim(), Answer,
                             StringComparison.OrdinalIgnoreCase);
    }
}