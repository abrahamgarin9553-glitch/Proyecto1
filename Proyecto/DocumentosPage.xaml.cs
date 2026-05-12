namespace Proyecto;

public partial class DocumentosPage : ContentPage
{
    List<Documento> documentos = new();

    public DocumentosPage()
    {
        InitializeComponent();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        documentos = DataService.Cargar<List<Documento>>("documentos");
        listaDocumentos.ItemsSource = null;
        listaDocumentos.ItemsSource = documentos;
    }

    void AgregarDocumento(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(entNomDoc.Text)) return;

        documentos.Add(new Documento
        {
            Nombre = entNomDoc.Text.Trim(),
            Vencimiento = string.IsNullOrWhiteSpace(entVencimiento.Text)
                          ? "Sin vencimiento" : entVencimiento.Text.Trim()
        });

        DataService.Guardar("documentos", documentos);
        entNomDoc.Text = "";
        entVencimiento.Text = "";
        listaDocumentos.ItemsSource = null;
        listaDocumentos.ItemsSource = documentos;
    }
}