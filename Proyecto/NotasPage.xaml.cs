namespace Proyecto;

public partial class NotasPage : ContentPage
{
    List<Nota> notas = new();

    public NotasPage()
    {
        InitializeComponent();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        notas = DataService.Cargar<List<Nota>>("notas");
        listaNotas.ItemsSource = null;
        listaNotas.ItemsSource = notas;
    }

    void AgregarNota(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(entTitulo.Text)) return;

        notas.Insert(0, new Nota
        {
            Titulo = entTitulo.Text.Trim(),
            Cuerpo = entCuerpo.Text?.Trim() ?? "",
            Fecha = DateTime.Now.ToString("dd/MM/yy")
        });

        DataService.Guardar("notas", notas);
        entTitulo.Text = "";
        entCuerpo.Text = "";
        listaNotas.ItemsSource = null;
        listaNotas.ItemsSource = notas;
    }
}