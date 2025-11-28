using ProyecoDeAplicaciones.BD;
namespace ProyecoDeAplicaciones;

public partial class GameImagesPage : ContentPage
{
    private DataBaseService _db;
    private GameImage SelectedImage;

    public GameImagesPage()
    {
        InitializeComponent();
        _db = App.DatabaseService;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        ImagesCollection.ItemsSource = await _db.GetGameImages();
    }

    private async void ImagesCollection_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is GameImage selected)
        {
            await DisplayAlert("Imagen seleccionada", $"Elegiste: {selected.Name}", "OK");

            Preferences.Set("SelectedGameImage", selected.Url);

            await Navigation.PopAsync();
        }
    }
    private void OnImageClicked(object sender, EventArgs e)
    {
        if (sender is Button btn && btn.BindingContext is GameImage img)
        {
            SelectedImage = img;
            DisplayAlert("Seleccionada", $"Elegiste: {img.Name}", "OK");
        }
    }

    private async void OnAddImageClicked(object sender, EventArgs e)
    {
        string name = await DisplayPromptAsync("Nueva Imagen", "Nombre de la imagen:");
        if (string.IsNullOrEmpty(name)) return;

        string url = await DisplayPromptAsync("Nueva Imagen", "URL de la imagen:");
        if (string.IsNullOrEmpty(url)) return;

        var img = new GameImage
        {
            Name = name,
            Url = url,
            IsDefault = false
        };

        await _db.AddImage(img);

        ImagesCollection.ItemsSource = await _db.GetGameImages();
    }


    private async void OnEditClicked(object sender, EventArgs e)
    {
        var img = (sender as Button)?.CommandParameter as GameImage;
        await Navigation.PushAsync(new GameImageEditPage(img));

    }

    private async void OnDeleteClicked(object sender, EventArgs e)
    {
        var image = (sender as Button).CommandParameter as GameImage;

        bool confirm = await DisplayAlert("Eliminar",
                                          $"¿Eliminar {image.Name}?",
                                          "Sí", "No");

        if (confirm)
        {
            await _db.DeleteImage(image);
            ImagesCollection.ItemsSource = await _db.GetGameImages();
        }
    }

}
