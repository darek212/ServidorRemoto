using ProyecoDeAplicaciones.BD;

namespace ProyecoDeAplicaciones
{
    public partial class SesionesPage : ContentPage
    {
        List<string> usuarios;
        DataBaseService db;

        public SesionesPage()
        {
            InitializeComponent();
            db = ServiceHelper.GetService<DataBaseService>();
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            CargarUsuarios();
            ColorHelper.AplicarColorFondo(this);
        }

        private void CargarUsuarios()
        {
            usuarios = PreferencesService.ObtenerUsuarios();
            ListaUsuarios.ItemsSource = null;
            ListaUsuarios.ItemsSource = usuarios;
        }

        private async void EditarClicked(object sender, EventArgs e)
        {
            if (sender is Button btn && btn.BindingContext is string usuarioActual)
            {
                string nuevoNombre = await DisplayPromptAsync(
                    "Editar usuario",
                    $"Nuevo nombre para '{usuarioActual}':",
                    initialValue: usuarioActual);

                if (string.IsNullOrWhiteSpace(nuevoNombre))
                    return;

                PreferencesService.RenombrarUsuario(usuarioActual, nuevoNombre);
                var user = await db.GetUser(usuarioActual);
                if (user != null)
                {
                    user.Username = nuevoNombre;
                    await db.UpdateUser(user);
                }

                CargarUsuarios();
            }
        }

        private async void ReiniciarClicked(object sender, EventArgs e)
        {
            if (sender is Button btn && btn.BindingContext is string usuario)
            {
                bool confirm = await DisplayAlert(
                    "Reiniciar",
                    $"¿Reiniciar el contador de '{usuario}'?",
                    "Sí", "No");

                if (!confirm) return;

                var user = await db.GetUser(usuario);

                if (user != null)
                {
                    user.TotalClicks = 0;
                    await db.UpdateUser(user);
                }

                await DisplayAlert("Listo", "Contador reiniciado.", "OK");
            }
        }

        private async void EliminarClicked(object sender, EventArgs e)
        {
            if (sender is Button btn && btn.BindingContext is string usuario)
            {
                bool confirm = await DisplayAlert(
                    "Eliminar usuario",
                    $"¿Eliminar por completo '{usuario}'?",
                    "Sí", "No");

                if (!confirm) return;

                // Borrar de preferencias
                PreferencesService.EliminarUsuario(usuario);

                // Borrar de la BD
                var user = await db.GetUser(usuario);
                if (user != null)
                    await db.DeleteUser(user);

                CargarUsuarios();
            }
        }

        private void CerrarSesionClicked(object sender, EventArgs e)
        {
            UserSession.CurrentUserId = 0;
            Application.Current.MainPage = new Login();
        }
    }
}

