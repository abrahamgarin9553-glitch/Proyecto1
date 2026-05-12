namespace Proyecto;

public partial class ServiciosPage : ContentPage
{
    List<Servicio> servicios = new List<Servicio>();

    public ServiciosPage()
    {
        InitializeComponent();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        servicios = DataService.Cargar<List<Servicio>>("servicios");
        listaServicios.ItemsSource = null;
        listaServicios.ItemsSource = servicios;
    }

    void AgregarServicio(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(entNombre.Text)) return;

        string fechaHoy = DateTime.Now.Day + "/"
                        + DateTime.Now.Month + "/"
                        + DateTime.Now.Year;

        servicios.Add(new Servicio
        {
            Nombre = entNombre.Text.Trim(),
            Categoria = pickerCat.SelectedItem?.ToString() ?? "General",
            Fecha = fechaHoy
        });

        DataService.Guardar("servicios", servicios);
        entNombre.Text = "";
        pickerCat.SelectedIndex = -1;
        listaServicios.ItemsSource = null;
        listaServicios.ItemsSource = servicios;
    }
}