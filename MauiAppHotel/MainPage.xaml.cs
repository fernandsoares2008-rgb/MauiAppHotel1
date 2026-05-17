namespace MauiAppHotel;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    private void Stepper_ValueChanged(object sender, ValueChangedEventArgs e)
    {
        lblHospedes.Text = $"Hóspedes: {e.NewValue}";
    }

    private async void Sobre_Clicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new SobrePage());
    }
}