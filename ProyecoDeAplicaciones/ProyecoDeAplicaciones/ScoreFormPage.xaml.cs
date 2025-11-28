using ProyecoDeAplicaciones.BD;

namespace ProyecoDeAplicaciones;

public partial class ScoreFormPage : ContentPage
{
    private DataBaseService db;
    private Score editingScore;

    public ScoreFormPage(Score score)
    {
        InitializeComponent();

        db = App.DatabaseService;
        editingScore = score;

        if (score != null)
        {
            PointsEntry.Text = score.Points.ToString();
        }
    }

    private async void OnSaveClicked(object sender, EventArgs e)
    {
        var user = await db.GetCurrentUserAsync();

        if (user == null)
        {
            await DisplayAlert("Error", "No se pudo obtener el usuario actual.", "OK");
            return;
        }

        int puntos = user.TotalClicks;

        if (editingScore == null)
        {
            var newScore = new Score
            {
                PlayerId = user.Id.ToString(),
                Points = puntos,
                Date = DateTime.Now
            };

            await db.AddScore(newScore);
        }
        else
        {
            editingScore.Points = puntos;
            editingScore.Date = DateTime.Now;
            await db.UpdateScore(editingScore);
        }

        await DisplayAlert("Guardado", $"Tu score ahora es {puntos} puntos.", "OK");
        await Navigation.PopAsync();
    }
}

