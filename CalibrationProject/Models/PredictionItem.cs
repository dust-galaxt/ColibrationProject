using SQLite;

namespace CalibrationProject.Models
{
    public class PredictionItem
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }
        
        public string Title { get; set; }

        public int Probobility { get; set; }

        public string Category { get; set; }

        public string CreationDate { get; set; }

        public int Confirm {  get; set; }

        public string Color { get; set; }



    }
}
