using System.Text.Json;

namespace Modulo_ventas.utilidades;

internal static class JsonStore
{
    private static string Ruta(string archivo)
    {
#if DEBUG
        // data/ desde el proyecto
        return Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, @"..\..\..", "data", archivo));
#else
        // data/ junto al ejecutable
        return Path.Combine(AppContext.BaseDirectory, "data", archivo);
#endif
    }

    public static List<T> Cargar<T>(string archivo)
    {
        var path = Ruta(archivo);
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        if (!File.Exists(path)) File.WriteAllText(path, "[]");
        var json = File.ReadAllText(path);
        return JsonSerializer.Deserialize<List<T>>(json) ?? new List<T>();
    }

    public static void Guardar<T>(IEnumerable<T> items, string archivo)
    {
        var path = Ruta(archivo);
        var json = JsonSerializer.Serialize(items, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(path, json);
    }
}