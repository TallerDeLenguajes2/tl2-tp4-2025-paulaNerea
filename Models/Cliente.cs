public class Cliente
{
    private string nombre;
    private string direccion;
    private string telefono;
    private string datos;

    public string Nombre { get => nombre; set => nombre = value; }
    public string Direccion { get => direccion; set => direccion = value; }
    public string Telefono { get => telefono; set => telefono = value; }
    public string Datos { get => datos; set => datos = value; }

    public Cliente()
    {
    }

    public Cliente(string nombre, string direccion, string telefono, string datos)
    {
        this.nombre = nombre;
        this.direccion = direccion;
        this.telefono = telefono;
        this.datos = datos;
    }
}