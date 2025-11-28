using SQLite;
namespace ProyecoDeAplicaciones.BD;

public class User
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }
    public string Username { get; set; }
    public int TotalClicks { get; set; }
    public static string CurrentUser { get; set; }
}