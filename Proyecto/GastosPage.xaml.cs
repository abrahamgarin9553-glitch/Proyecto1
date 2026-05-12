namespace Proyecto;

public class GastoVM
{
    public string Concepto { get; set; } = "";
    public double Monto { get; set; }
    public string MontoTexto => "$" + Monto.ToString("0.00");
}

public partial class GastosPage : ContentPage
{
    List<Gasto> gastos = new();

    public GastosPage()
    {
        InitializeComponent();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        gastos = DataService.Cargar<List<Gasto>>("gastos");
        Refrescar();
    }

    void AgregarGasto(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(entConcepto.Text)) return;
        double.TryParse(entMonto.Text, out double monto);

        gastos.Add(new Gasto { Concepto = entConcepto.Text.Trim(), Monto = monto });
        DataService.Guardar("gastos", gastos);
        entConcepto.Text = "";
        entMonto.Text = "";
        Refrescar();
    }

    void Refrescar()
    {
        lblTotal.Text = "$" + gastos.Sum(g => g.Monto).ToString("0.00");
        listaGastos.ItemsSource = null;
        listaGastos.ItemsSource = gastos.Select(g =>
            new GastoVM { Concepto = g.Concepto, Monto = g.Monto }).ToList();
    }
}