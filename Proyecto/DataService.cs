using System.Text.Json;

namespace Proyecto;

public class Servicio
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Nombre { get; set; } = "";
    public string Categoria { get; set; } = "";
    public string Fecha { get; set; } = "";
}

public class Gasto
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Concepto { get; set; } = "";
    public double Monto { get; set; }
}

public class Documento
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Nombre { get; set; } = "";
    public string Vencimiento { get; set; } = "";
}

public class Compra
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Producto { get; set; } = "";
    public string Precio { get; set; } = "";
    public bool Comprado { get; set; } = false;
}

public class Nota
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Titulo { get; set; } = "";
    public string Cuerpo { get; set; } = "";
    public string Fecha { get; set; } = "";
}

public class VehiculoData
{
    public string Nombre { get; set; } = "Mi Vehículo";
    public string Marca { get; set; } = "";
    public string Modelo { get; set; } = "";
    public string Año { get; set; } = "";
    public string Placa { get; set; } = "";
    public string Km { get; set; } = "";
}

public static class DataService
{
    static string Path(string name) =>
        System.IO.Path.Combine(FileSystem.AppDataDirectory, name + ".json");

    public static void Guardar<T>(string nombre, T data)
    {
        var json = JsonSerializer.Serialize(data);
        File.WriteAllText(Path(nombre), json);
    }

    public static T Cargar<T>(string nombre) where T : new()
    {
        var p = Path(nombre);
        if (!File.Exists(p)) return new T();
        try
        {
            var json = File.ReadAllText(p);
            return JsonSerializer.Deserialize<T>(json) ?? new T();
        }
        catch { return new T(); }
    }
}