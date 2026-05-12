namespace Proyecto;

public partial class VehiculoPage : ContentPage
{
    public VehiculoPage()
    {
        InitializeComponent();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        var v = DataService.Cargar<VehiculoData>("vehiculo");
        entNombre.Text = v.Nombre;
        entMarca.Text = v.Marca;
        entModelo.Text = v.Modelo;
        entAño.Text = v.Año;
        entPlaca.Text = v.Placa;
        entKm.Text = v.Km;
        lblNombreVeh.Text = string.IsNullOrEmpty(v.Marca) ? "Mi Vehículo" : v.Marca + " " + v.Modelo;
        lblPlacaVeh.Text = string.IsNullOrEmpty(v.Placa) ? "Sin placa" : v.Placa;
    }

    async void GuardarVehiculo(object sender, EventArgs e)
    {
        var v = new VehiculoData
        {
            Nombre = entNombre.Text ?? "",
            Marca = entMarca.Text ?? "",
            Modelo = entModelo.Text ?? "",
            Año = entAño.Text ?? "",
            Placa = entPlaca.Text?.ToUpper() ?? "",
            Km = entKm.Text ?? ""
        };
        DataService.Guardar("vehiculo", v);
        lblNombreVeh.Text = string.IsNullOrEmpty(v.Marca) ? "Mi Vehículo" : v.Marca + " " + v.Modelo;
        lblPlacaVeh.Text = string.IsNullOrEmpty(v.Placa) ? "Sin placa" : v.Placa;
        await DisplayAlert("✓", "Vehículo guardado", "OK");
    }
}