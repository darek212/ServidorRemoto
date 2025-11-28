using ProyecoDeAplicaciones.BD;

namespace ProyecoDeAplicaciones
{
    public partial class Login : ContentPage
    {
        private readonly DataBaseService db;

        public Login()
        {
            InitializeComponent();
            db = ServiceHelper.GetService<DataBaseService>();

            var usuarios = PreferencesService.ObtenerUsuarios();
            PickerUsuarios.ItemsSource = usuarios;
        }

        private async void LoginClicked(object sender, EventArgs e)
        {
            string username = EntryUsername.Text?.Trim();

            if (string.IsNullOrWhiteSpace(username))
            {
                LblError.Text = "Ingresa un usuario.";
                LblError.IsVisible = true;
                return;
            }

            PreferencesService.GuardarUsuario(username);

            var user = await db.GetUserByName(username);

            if (user == null)
            {
                user = new User
                {
                    Username = username,
                    TotalClicks = 0
                };

                await db.AddUser(user);
                user = await db.GetUser(username);
            }
            UserSession.CurrentUserId = user.Id;
            Application.Current.MainPage = new AppShell();
            Routing.RegisterRoute("SesionesPage", typeof(SesionesPage));

        }
        private void UsuarioSeleccionado(object sender, EventArgs e)
        {
            if (PickerUsuarios.SelectedItem is string usuario)
            {
                EntryUsername.Text = usuario;
            }
        }
    }
}

