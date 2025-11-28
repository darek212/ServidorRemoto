using ProyecoDeAplicaciones.BD;

namespace ProyecoDeAplicaciones
{
    public partial class App : Application
    {
        private readonly DataBaseService db;

        public App(Login login, DataBaseService database)
        {
            InitializeComponent();

            db = database;

            MainPage = new NavigationPage(login);

            InicializarImagenes();

        }
        public static DataBaseService DatabaseService =>
            IPlatformApplication.Current?.Services.GetService<DataBaseService>();
        private async void InicializarImagenes()
        {

            var lista = await db.GetGameImages();

            if (lista.Count == 0)
            {
                await db.AddImage(new GameImage
                {
                    Name = "Gato feliz",
                    Url = "https://tse1.mm.bing.net/th/id/OIP.0NhCsOHKtWGOMGsnuYje9QHaG1?rs=1&pid=ImgDetMain&o=7&rm=3",
                    IsDefault = true
                });

                await db.AddImage(new GameImage
                {
                    Name = "Perro kawaii",
                    Url = "https://images.wikidexcdn.net/mwuploads/wikidex/thumb/f/f2/latest/20150621181400/Eevee.png/1200px-Eevee.png",
                    IsDefault = false
                });

                await db.AddImage(new GameImage
                {
                    Name = "Pikachu",
                    Url = "https://images.wikidexcdn.net/mwuploads/wikidex/thumb/d/d4/latest/20230112155821/Ferrosaco.png/800px-Ferrosaco.png",
                    IsDefault = false
                });

            }
        }
    }
}
