using System.Text.Json;

public class accesoDatosCadeteria
{
    public Cadeteria Obtener()
    {
        string ruta = "json/Cadeteria.json";
        try
        {
            string jsonString = File.ReadAllText(ruta);
            Cadeteria cadeteria = JsonSerializer.Deserialize<Cadeteria>(jsonString);
            return cadeteria;
        }
        catch (System.Exception)
        {
            Console.WriteLine("Error al leer desde el archivo JSON.");
            return new Cadeteria("Nueva Cadeteria", "Sin Número");
        }  
    }
}
