using ProyecoDeAplicaciones.BD;

namespace ProyecoDeAplicaciones;

public partial class GameImageEditPage : ContentPage
{
    private readonly DataBaseService db;
    private GameImage image;

    public GameImageEditPage(GameImage image)
    {
        InitializeComponent();

        db = App.DatabaseService;
        image = image;
        ColorHelper.AplicarColorFondo(this);

        NameEntry.Text = image.Name;
        UrlEntry.Text = image.Url;
    }

    private async void OnSaveClicked(object sender, EventArgs e)
    {
        image.Name = NameEntry.Text;
        image.Url = UrlEntry.Text;

        await db.UpdateImage(image);

        await DisplayAlert("Éxito", "Imagen actualizada", "OK");

        await Navigation.PopAsync();
    }
}
