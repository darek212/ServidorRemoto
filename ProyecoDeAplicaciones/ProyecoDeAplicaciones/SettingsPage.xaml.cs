using ProyecoDeAplicaciones.BD;

namespace ProyecoDeAplicaciones;

public partial class SettingsPage : ContentPage
{
    string fuenteSeleccionada = "Arial";
    public SettingsPage()
    {
        InitializeComponent();
        ColorHelper.AplicarColorFondo(this);
    }

    private async void CambiarColor(object sender, EventArgs e)
    {
        if (sender is Button btn)
        {
            string colorHex = btn.BackgroundColor.ToHex();

            PreferencesService.GuardarColorFondo(colorHex);

            await DisplayAlert("Listo", "Color cambiado correctamente.", "OK");
        }
    }
    private void Fuente_Clicked(object sender, EventArgs e)
    {
        if (sender is Button btn)
            fuenteSeleccionada = btn.Text;
    }

    private void Aplicar_Clicked(object sender, EventArgs e)
    {
        App.Current.Resources["SettingsPage"] = fuenteSeleccionada;
    }
}