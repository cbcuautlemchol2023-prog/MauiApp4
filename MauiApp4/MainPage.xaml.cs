namespace MauiApp4;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    private async void AgregarFreno(object sender, EventArgs e)
    {
        await DisplayAlertAsync("Carrito", "Frenos agregados al carrito", "OK");
    }

    private async void AgregarCadena(object sender, EventArgs e)
    {
        await DisplayAlertAsync("Carrito", "Cadena agregada al carrito", "OK");
    }

    private async void AgregarLlanta(object sender, EventArgs e)
    {
        await DisplayAlertAsync("Carrito", "Llanta agregada al carrito", "OK");
    }

    private async void AgregarPedal(object sender, EventArgs e)
    {
        await DisplayAlertAsync("Carrito", "Pedales agregados al carrito", "OK");
    }
}