using CalibrationProject.ViewModels;

namespace CalibrationProject;

public partial class AddPrediction : ContentPage
{
	public AddPrediction()
	{
		InitializeComponent();
        BindingContext = new MainViewModel();
    }
}