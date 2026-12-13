using SQLite;

namespace AndroneLarisaLab7_2.Models;

public class ShopList
{
    [PrimaryKey, AutoIncrement]
    public int ID { get; set; }

    [MaxLength(250), Unique]
    public string Description { get; set; } = string.Empty;

    public DateTime Date { get; set; }

    // Sarcina 2
    public decimal Budget { get; set; }
}