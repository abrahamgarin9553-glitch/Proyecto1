namespace Proyecto;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        Refrescar();
    }

    void Refrescar()
    {
        int hora = DateTime.Now.Hour;
        lblSaludo.Text = hora < 12 ? "BUENOS DÍAS" : hora < 19 ? "BUENAS TARDES" : "BUENAS NOCHES";

        var vehiculo = DataService.Cargar<VehiculoData>("vehiculo");
        lblVehiculo.Text = string.IsNullOrEmpty(vehiculo.Marca)
            ? "AutoAgenda Pro"
            : vehiculo.Marca + " " + vehiculo.Modelo;
        lblKmDash.Text = string.IsNullOrEmpty(vehiculo.Km) ? "—" : vehiculo.Km + " km";

        var servicios = DataService.Cargar<List<Servicio>>("servicios");
        var gastos = DataService.Cargar<List<Gasto>>("gastos");
        var documentos = DataService.Cargar<List<Documento>>("documentos");
        var compras = DataService.Cargar<List<Compra>>("compras");
        var notas = DataService.Cargar<List<Nota>>("notas");

        numServicios.Text = servicios.Count.ToString();
        numGastos.Text = "$" + gastos.Sum(g => g.Monto).ToString();
        numDocumentos.Text = documentos.Count.ToString();
        numCompras.Text = compras.Count(c => !c.Comprado).ToString();
        numNotas.Text = notas.Count.ToString();

        previewServicios.ItemsSource = servicios.Take(3).ToList();
    }

    async void OnCardTapped(object? sender, TappedEventArgs e)
    {
        var destino = e.Parameter?.ToString();
        Page? pagina = destino switch
        {
            "Servicios" => new ServiciosPage(),
            "Gastos" => new GastosPage(),
            "Documentos" => new DocumentosPage(),
            "Compras" => new ComprasPage(),
            "Notas" => new NotasPage(),
            "Vehiculo" => new VehiculoPage(),
            _ => null
        };

        if (pagina != null)
            await Navigation.PushAsync(pagina);
    }
}