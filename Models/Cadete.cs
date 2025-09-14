public class Cadete
{
    private int id;
    private string nombre;
    private string direccion;
    private string telefono;
    // private List<Pedido> pedidos = new List<Pedido>();

    public int Id { get => id; set => id = value; }
    public string Nombre { get => nombre; set => nombre = value; }
    public string Direccion { get => direccion; set => direccion = value; }
    public string Telefono { get => telefono; set => telefono = value; }
    // public List<Pedido> Pedidos { get => pedidos; }

    public Cadete()
    {
    }

    public Cadete(int id, string nombre, string direccion, string telefono)
    {
        this.id = id;
        this.nombre = nombre;
        this.direccion = direccion;
        this.telefono = telefono;
    }

    // --- Mostrar Datos ---
    public string InfoCadete()
    {
        return $"ID: {id} - Nombre: {nombre} - Direccion: {direccion} - Telefono: {telefono}";
    }

}