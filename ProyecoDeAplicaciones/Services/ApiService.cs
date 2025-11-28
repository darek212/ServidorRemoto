using System.Net.Http.Json;
using ProyecoDeAplicaciones.BD;
using System.Text.Json;

namespace ProyecoDeAplicaciones.Services
{
    public class ApiService
    {
        private readonly HttpClient _http;
        public ApiService(string baseUrl)
        {
            _http = new HttpClient { BaseAddress = new Uri(baseUrl) };
        }

        // Users
        public async Task<User> GetUserById(int id)
        {
            return await _http.GetFromJsonAsync<User>($"api/users/{id}");
        }

        public async Task<User> GetUserByName(string name)
        {
            var res = await _http.GetAsync($"api/users/byname/{Uri.EscapeDataString(name)}");
            if (!res.IsSuccessStatusCode) return null;
            return await res.Content.ReadFromJsonAsync<User>();
        }

        public async Task<User> CreateUser(User u)
        {
            var res = await _http.PostAsJsonAsync("api/users", u);
            res.EnsureSuccessStatusCode();
            return await res.Content.ReadFromJsonAsync<User>();
        }

        public async Task<List<User>> GetAllUsers()
        {
            return await _http.GetFromJsonAsync<List<User>>("api/users");
        }

        // Images
        public async Task<List<GameImage>> GetImages()
        {
            return await _http.GetFromJsonAsync<List<GameImage>>("api/gameimages");
        }

        public async Task<GameImage> CreateImage(GameImage img)
        {
            var res = await _http.PostAsJsonAsync("api/gameimages", img);
            res.EnsureSuccessStatusCode();
            return await res.Content.ReadFromJsonAsync<GameImage>();
        }

        // Scores
        public async Task<List<Score>> GetScores()
        {
            return await _http.GetFromJsonAsync<List<Score>>("api/scores");
        }

        public async Task<Score> CreateScore(Score s)
        {
            var res = await _http.PostAsJsonAsync("api/scores", s);
            res.EnsureSuccessStatusCode();
            return await res.Content.ReadFromJsonAsync<Score>();
        }
    }
}