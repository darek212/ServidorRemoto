using ProyecoDeAplicaciones.BD;

namespace ProyecoDeAplicaciones;

public partial class ScorePage : ContentPage
{
    private DataBaseService db;

    public ScorePage()
    {
        InitializeComponent();
        db = App.DatabaseService;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        ScoresCollection.ItemsSource = await db.GetScores();
    }

    private async void OnAddClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new ScoreFormPage(null)); 
    }

    private async void OnEditClicked(object sender, EventArgs e)
    {
        var score = (sender as Button).CommandParameter as Score;
        await Navigation.PushAsync(new ScoreFormPage(score)); 
    }

    private async void OnDeleteClicked(object sender, EventArgs e)
    {
        var score = (sender as Button).CommandParameter as Score;

        bool confirm = await DisplayAlert("Eliminar",
                                          "¿Eliminar tu score?",
                                          "Sí", "No");

        if (confirm)
        {
            await db.DeleteScore(score);
            ScoresCollection.ItemsSource = await db.GetScores();
        }
    }
}
