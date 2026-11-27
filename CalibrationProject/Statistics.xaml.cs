using CalibrationProject.ViewModels;

namespace CalibrationProject;

public partial class Statistics : ContentPage
{
	public Statistics()
	{
		InitializeComponent();
        BindingContext = new MainViewModel();
    }
}