using CalibrationProject.ViewModels;

namespace CalibrationProject
{
    public partial class MainPage : ContentPage
    {

        public MainPage()
        {
            InitializeComponent();
            BindingContext = new MainViewModel();
            
        }
        


    }
}
