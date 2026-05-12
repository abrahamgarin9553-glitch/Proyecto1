namespace Proyecto;

public partial class ComprasPage : ContentPage
{
    List<Compra> compras = new();

    public ComprasPage()
    {
        InitializeComponent();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        compras = DataService.Cargar<List<Compra>>("compras");
        listaCompras.ItemsSource = null;
        listaCompras.ItemsSource = compras;
    }

    void AgregarCompra(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(entProducto.Text)) return;

        compras.Add(new Compra
        {
            Producto = entProducto.Text.Trim(),
            Precio = string.IsNullOrWhiteSpace(entPrecio.Text)
                       ? "Sin precio" : "$" + entPrecio.Text
        });

        DataService.Guardar("compras", compras);
        entProducto.Text = "";
        entPrecio.Text = "";
        listaCompras.ItemsSource = null;
        listaCompras.ItemsSource = compras;
    }

    void OnCheckChanged(object sender, CheckedChangedEventArgs e)
    {
        DataService.Guardar("compras", compras);
    }
}