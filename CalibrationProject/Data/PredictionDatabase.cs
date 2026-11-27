using CalibrationProject.Models;
using SQLite;

namespace CalibrationProject.Data
{
    public class PredictionDatabase
    {
        private readonly SQLiteAsyncConnection _connection;

        public PredictionDatabase()
        {
            string dbPath = Path.Combine(FileSystem.AppDataDirectory, "Predictions.db");
            _connection = new SQLiteAsyncConnection(dbPath);
            _connection.CreateTableAsync<PredictionItem>().Wait();

        }

        public Task<List<PredictionItem>> GetItems()
        {
            return _connection.Table<PredictionItem>().ToListAsync();
        }

        public Task<int> SaveItem(PredictionItem item)
        {
            if (item.Id == 0)
            { return _connection.InsertAsync(item); }
            else
            { return _connection.UpdateAsync(item); }
        }

        public Task DeleteItem(PredictionItem item)
        {
            return _connection.DeleteAsync(item);
        }

        public Task ConfirmItem(PredictionItem item)
        {
            var temp = item;
            temp.Confirm = 1;
            temp.Color = "Green";
            return _connection.UpdateAsync(temp);
        }
        public Task DenyItem(PredictionItem item)
        {
            var temp = item;
            temp.Confirm = -1;
            temp.Color = "Red";
            return _connection.UpdateAsync(temp);
        }

    }
}
