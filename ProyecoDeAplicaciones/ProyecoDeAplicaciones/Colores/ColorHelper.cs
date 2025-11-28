using ProyecoDeAplicaciones.BD;
namespace ProyecoDeAplicaciones;

public static class ColorHelper
{
    public static void AplicarColorFondo(Page page)
    {
        string color = PreferencesService.ObtenerColorFondo();

        try
        {
            page.BackgroundColor = Color.FromArgb(color);
        }
        catch
        {
            page.BackgroundColor = Colors.White;
        }
    }
}