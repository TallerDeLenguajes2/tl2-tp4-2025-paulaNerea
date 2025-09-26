using System.Text.Json;
public class accesoDatosCadetes
{
    public List<Cadete> Obtener()
    {
        string ruta = "json/Cadetes.json";
        try
        {
            string jsonString = File.ReadAllText(ruta);
            List<Cadete> cadetes = JsonSerializer.Deserialize<List<Cadete>>(jsonString);
            return cadetes;
        }
        catch (System.Exception)
        {
            Console.WriteLine("Error al leer desde el archivo JSON.");
            return new List<Cadete>();
        } 
    }
}