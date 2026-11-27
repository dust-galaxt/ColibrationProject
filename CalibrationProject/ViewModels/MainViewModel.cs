using CalibrationProject.Data;
using CalibrationProject.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;


namespace CalibrationProject.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {
        private readonly PredictionDatabase _database;

        [ObservableProperty]
        private ObservableCollection<PredictionItem> predictionItems;

        [ObservableProperty]
        private ObservableCollection<PredictionItem> archivePredictionItems;

        [ObservableProperty]
        private ObservableCollection<PredictionItem> viewarchivePredictionItems;

        [ObservableProperty]
        private ObservableCollection<PredictionItem> waitPredictionItems;

        [ObservableProperty]
        private string newPredictionText = "";

        [ObservableProperty]
        private string newPredictionProbobility = "";

        [ObservableProperty]
        private string newPredictionCategory = "";


        [ObservableProperty]
        private string accuraterating = "";


        [ObservableProperty]
        private string colibrationrating = "";

        [ObservableProperty]
        private string categoryInput = "";


        [ObservableProperty]
        private string lastMounsCheck = "False";


        public MainViewModel()
        {
            _database = new PredictionDatabase();
            StartLoadItems();
        }

        [RelayCommand]
        public async void GoToMainPage()
        {
            LoadItems();
            Shell.Current.GoToAsync("//MainPage");
            
        }
        [RelayCommand]
        public async void GoToStatisticPage()
        {
            LoadItems();
            Shell.Current.GoToAsync("//Statistics");
            
        }
        [RelayCommand]
        public async void GoToAddPredictionPage()
        {
            LoadItems();
            NewPredictionText = "";
            NewPredictionProbobility = "";
            NewPredictionCategory = "";
            Shell.Current.GoToAsync("//AddPrediction");
        }

        [RelayCommand]
        public async void ConfirmPrediction(PredictionItem item)
        {
            
            await _database.ConfirmItem(item);
            LoadItems();

        }
        [RelayCommand]
        public async void DenyPrediction(PredictionItem item)
        {
            
            await _database.DenyItem(item);
            LoadItems();
        }

        [RelayCommand]
        private async void LoadItems()
        {
            var items = await _database.GetItems();
            
            PredictionItems.Clear();
            foreach (var item in items)
            {
                PredictionItems.Add(item);
            }
            
            ArchivePredictionItems.Clear();
            foreach (var item in items.Where(i => i.Confirm != 0).ToList())
            {
                ArchivePredictionItems.Add(item);
            }
            
            WaitPredictionItems.Clear();
            foreach (var item in items.Where(i => i.Confirm == 0).ToList())
            {
                WaitPredictionItems.Add(item);
            }
            ViewarchivePredictionItems.Clear();

            if (LastMounsCheck == "True")
            {
                if (CategoryInput == "")
                {
                    foreach (var item in items.Where(i => i.Confirm != 0).Where(i => DateOnly.FromDateTime(DateTime.Today) >= DateOnly.Parse(i.CreationDate).AddMonths(1) == true).ToList())
                    {
                        ViewarchivePredictionItems.Add(item);
                    }
                }
                else
                {
                    foreach (var item in items.Where(i => i.Confirm != 0).Where(i => i.Category == CategoryInput).Where(i => DateOnly.FromDateTime(DateTime.Today) >= DateOnly.Parse(i.CreationDate).AddMonths(1) == true).ToList())
                    {
                        ViewarchivePredictionItems.Add(item);
                    }
                }
            }
            else
            {
                if (CategoryInput == "")
                {
                    foreach (var item in items.Where(i => i.Confirm != 0).ToList())
                    {
                        ViewarchivePredictionItems.Add(item);
                    }
                }
                else
                {
                    foreach (var item in items.Where(i => i.Confirm != 0).Where(i => i.Category == CategoryInput).ToList())
                    {
                        ViewarchivePredictionItems.Add(item);
                    }
                }
            }

            int countofelements = 0;
            int countofcorrect = 0;
            double mathvaiting = 0;

            if (ViewarchivePredictionItems.Count() > 0) {

                

                foreach (PredictionItem i in ViewarchivePredictionItems.ToList())
                {
                    countofelements = countofelements + 1;
                    mathvaiting = mathvaiting + ((double)i.Probobility / 100);
                    if (i.Confirm == 1)
                        { countofcorrect = countofcorrect + 1; }
                 }
                
                

                double at = ((double)countofcorrect / (double)countofelements) * 100;
                
                double colibrate = ((double)countofcorrect / mathvaiting) - 1;

                Accuraterating = "Accurate: " + Math.Round(at).ToString() + "%";
                Colibrationrating = "Colibration deviation: " + colibrate.ToString();
            }
            else
            {
                Accuraterating = "Accurate: ";
                Colibrationrating = "Colibration deviation:";
            }


        }
        private async void StartLoadItems()
        {
            var items = await _database.GetItems();
            PredictionItems = new ObservableCollection<PredictionItem>(items);
            ArchivePredictionItems = new ObservableCollection<PredictionItem>(items.Where(i => i.Confirm != 0).ToList());
            WaitPredictionItems = new ObservableCollection<PredictionItem>(items.Where(i => i.Confirm == 0).ToList());
            ViewarchivePredictionItems = new ObservableCollection<PredictionItem>(items.Where(i => i.Confirm != 0).ToList());

        }


        [RelayCommand]
        public async void AddPrediction()
        {
            
            if (!string.IsNullOrEmpty(NewPredictionText) && !string.IsNullOrEmpty(NewPredictionProbobility))
            {
                if (int.TryParse(NewPredictionProbobility, out int numProbobility))
                {
                    if (numProbobility >= 1 && numProbobility <= 99)
                    {
                        var newItem = new PredictionItem { Title = NewPredictionText, Probobility = numProbobility, Category = NewPredictionCategory, Confirm = 0, CreationDate = DateOnly.FromDateTime(DateTime.Today).ToString(), Color = "" };
                        await _database.SaveItem(newItem);
                        NewPredictionText = "";
                        NewPredictionProbobility = "";
                        NewPredictionCategory = "";
                        GoToMainPage();
                        LoadItems();
                        
                    }
                }
                else
                {
                    NewPredictionProbobility = "";
                }
            }
        }

        [RelayCommand]
        public async void DeletePrediction(PredictionItem item)
        {
            await _database.DeleteItem(item);
            LoadItems();
        }
    }
}
