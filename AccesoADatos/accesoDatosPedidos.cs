using System.Text.Json;
using System.IO;
using System.Collections.Generic; 

public class accesoDatosPedidos
{
    public List<Pedido> Obtener()
    {
        string ruta = "json/Pedidos.json";
        try
        {
            string jsonString = File.ReadAllText(ruta);
            List<Pedido> pedidos = JsonSerializer.Deserialize<List<Pedido>>(jsonString);
            return pedidos;
        }
        catch (System.Exception)
        {
            Console.WriteLine("Error al leer desde el archivo JSON.");
            return [];
        }
    }

    public void Guardar(List<Pedido> Pedidos)
    {
        string ruta = "json/Pedidos.json";
        try
        {
            string jsonString = JsonSerializer.Serialize(Pedidos);
            File.WriteAllText(ruta, jsonString);
        }
        catch (System.Exception)
        {
            Console.WriteLine("Error al guardar en el archivo JSON.");
        } 
        
    }

}
