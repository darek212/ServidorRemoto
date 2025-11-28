using SQLite;

namespace ProyecoDeAplicaciones.BD;

public class DataBaseService
{
    private readonly SQLiteAsyncConnection db;

    public DataBaseService(string Path)
    {
        db = new SQLiteAsyncConnection(Path);
        db.CreateTableAsync<User>().Wait();
        db.CreateTableAsync<GameImage>().Wait();
        db.CreateTableAsync<Score>().Wait();
    }

    public Task<User> GetUser(string username)
    {
        return db.Table<User>().Where(x => x.Username == username).FirstOrDefaultAsync();
    }
    public Task<int> AddUser(User user)
    {
        return db.InsertAsync(user);
    }
    public Task<int> UpdateUser(User user)
    {
        return db.UpdateAsync(user);
    }
    public Task<List<User>> GetUsers()
    {
        return db.Table<User>().ToListAsync();
    }
    public Task<int> DeleteUser(User user)
    {
        return db.DeleteAsync(user);
    }
    public Task<List<GameImage>> GetGameImages()
    {
        return db.Table<GameImage>().ToListAsync();
    }

    public Task<GameImage> GetGameImage(int id)
    {
        return db.Table<GameImage>()
                 .Where(i => i.Id == id)
                 .FirstOrDefaultAsync();
    }
    public Task<int> AddImage(GameImage image)
    {
        return db.InsertAsync(image);
    }
    public Task<int> UpdateImage(GameImage image)
    {
        return db.UpdateAsync(image);
    }
    public Task<int> DeleteImage(GameImage image)
    {
        return db.DeleteAsync(image);
    }
    public Task<List<Score>> GetScores()
    {
        return db.Table<Score>().OrderByDescending(s => s.Points).ToListAsync();
    }
    public Task<int> AddScore(Score score)
    {
        return db.InsertAsync(score);
    }
    public Task<int> UpdateScore(Score score)
    {
        return db.UpdateAsync(score);
    }
    public Task<int> DeleteScore(Score score)
    {
        return db.DeleteAsync(score);
    }
    public async Task<User> GetCurrentUserAsync()
    {
        return await db.Table<User>()
            .Where(u => u.Id == UserSession.CurrentUserId)
            .FirstOrDefaultAsync();
    }
    public Task<User> GetUserByName(string username)
    {
        return db.Table<User>()
                 .Where(u => u.Username == username)
                 .FirstOrDefaultAsync();
    }

}

