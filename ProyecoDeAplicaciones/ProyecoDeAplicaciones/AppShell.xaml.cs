using ProyecoDeAplicaciones.BD;

namespace ProyecoDeAplicaciones
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
        }
        protected override void OnAppearing()
        {
            base.OnAppearing();

            string color = PreferencesService.ObtenerColorFondo();

            this.BackgroundColor = Color.FromArgb(color);
        }
    }

}
