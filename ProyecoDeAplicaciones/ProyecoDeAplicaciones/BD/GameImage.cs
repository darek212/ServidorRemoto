using SQLite;
namespace ProyecoDeAplicaciones.BD;

public class GameImage
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }
    public string Name { get; set; }      
    public string Url { get; set; }       
    public bool IsDefault { get; set; }   
}