using Microsoft.Maui.Layouts;
using ProyecoDeAplicaciones.BD;

namespace ProyecoDeAplicaciones
{
    public partial class MainPage : ContentPage
    {
        User currentUser;
        DataBaseService db;
        Random rand = new Random();

        public MainPage()
        {
            InitializeComponent();
            db = ServiceHelper.GetService<DataBaseService>();
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            ColorHelper.AplicarColorFondo(this);

            var img = Preferences.Get("SelectedGameImage", "default.png");
            Personaje.Source = img;

            int userId = UserSession.CurrentUserId;

            if (userId > 0)
            {
                await Init(userId);
            }
        }

        public async Task Init(int userId)
        {
            string username = await db.GetUsers()
                .ContinueWith(t => t.Result.FirstOrDefault(u => u.Id == userId)?.Username);

            if (string.IsNullOrEmpty(username))
                return;

            currentUser = await db.GetUser(username);

            if (currentUser == null)
                return;

            Puntuacion.Text = $"Clicks: {currentUser.TotalClicks}";
        }

        private async void CharacterTapped(object sender, EventArgs e)
        {
            if (currentUser == null)
                return;

            currentUser.TotalClicks++;

            Puntuacion.Text = $"Clicks: {currentUser.TotalClicks}";

            MoveCharacter();

            await db.UpdateUser(currentUser);
        }

        private void MoveCharacter()
        {
            double x = rand.NextDouble();
            double y = rand.NextDouble();

            AbsoluteLayout.SetLayoutBounds(Personaje, new Rect(x, y, -1, -1));
            AbsoluteLayout.SetLayoutFlags(Personaje, AbsoluteLayoutFlags.PositionProportional);
        }
    }
}
