using SQLite;

namespace ProyecoDeAplicaciones.BD
{
    public class Score
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        public String PlayerId { get; set; }   
        public int Points { get; set; }     
        public DateTime Date { get; set; }  
    }
}