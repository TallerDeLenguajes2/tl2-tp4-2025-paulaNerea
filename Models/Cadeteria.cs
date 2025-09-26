public class Cadeteria
{
    private string nombre;
    private string telefono;
    private List<Cadete> cadetes = new List<Cadete>();
    private List<Pedido> pedidos = new List<Pedido>();

    public string Nombre { get => nombre; set => nombre = value; }
    public string Telefono { get => telefono; set => telefono = value; }
    public List<Cadete> Cadetes { get => cadetes; }
    public List<Pedido> Pedidos { get => pedidos; set => pedidos = value; }

    public Cadeteria()
    {
    }

    public Cadeteria(string nombre, string telefono)
    {
        this.nombre = nombre;
        this.telefono = telefono;
    }

    //--- Manejo de Cadetes ---
    public void CargarCadete(int id, string nombre, string direccion, string telefono)
    {
        Cadete cadete = new Cadete(id, nombre, direccion, telefono);
        cadetes.Add(cadete);
    }
    public void QuitarCadete(int id)
    {
        Cadete cadete = BuscarCadetePorID(id);
        cadetes.Remove(cadete);
    }

    // ---Manejo de Pedidos ---
    public void CargarPedido(int nro, string obs, string nombreCliente, string direccionCliente, string telefonoCliente, string datosCliente)
    {
        Pedido pedido = new Pedido(nro, obs, nombreCliente, direccionCliente, telefonoCliente, datosCliente);
        if (!ExistePedido(pedido.Nro))
        {
            pedidos.Add(pedido);
        } 
    }
    public void QuitarPedido(int nro)
    {
        Pedido pedido = BuscarPedido(nro);
        pedidos.Remove(pedido);
    }

    public bool AsignarPedido(int id_cadete, int nro_pedido)
    {
        Cadete cadete = BuscarCadetePorID(id_cadete);
        Pedido pedido = BuscarPedido(nro_pedido);

        if (cadete != null && pedido != null)
        {
            pedido.CadeteAsignado = cadete;
            return true;
        }
        else
        {
            return false;
        }
    }

    public bool ExistePedido(int nro_pedido)
    {
        return pedidos.Any(p => p.Nro == nro_pedido);
    }

    // -- Estadísticas ---
    public int MontoGanado()
    {
        int total = 0;
        foreach (var cadete in cadetes)
        {
            total += JornalACobrar(cadete.Id);
        }

        return total;
    }
    public int JornalACobrar(int id_cadete)
    {
        Cadete cadete = BuscarCadetePorID(id_cadete);
        if (cadete != null)
        {
            int envios = pedidos.Count(x => x.CadeteAsignado != null && x.CadeteAsignado.Id == id_cadete);
            return 500 * envios;
        }
        return 0;
    }

    // --- Búsquedas ---
    public Cadete BuscarCadetePorID(int id)
    {
        return cadetes.FirstOrDefault(x => x.Id == id); //FirstOrDefault En caso de no encontrar coincidencias, devuelve NULL
    }

    public Pedido BuscarPedido(int nro)
    {
        return pedidos.FirstOrDefault(x => x.Nro == nro);
    }

    //  --- Informe ---
    public List<string> InformeFinal()
    {
        List<string> Informe =
        [
            $">> Monto Ganado: ${MontoGanado()}",
            $"\n>> Cant. de envios por cadete: ",
        ];

        int totalEnvios = pedidos.Count(p => p.CadeteAsignado != null && p.Estado == EstadoPedido.Entregado);
        foreach (var cadete in cadetes)
        {
            int totalEntregados = pedidos.Count(p => p.CadeteAsignado != null && p.CadeteAsignado.Id == cadete.Id && p.Estado == EstadoPedido.Entregado);
            Informe.Add($"{cadete.Nombre} - Envios: {totalEntregados} - Jornal a Cobrar: ${JornalACobrar(cadete.Id)}");
        }
        float promedioEnvios = cadetes.Count > 0 ? (float)totalEnvios / cadetes.Count : 0;
        Informe.Add($"\n>> Promedio de envios por cadete: {promedioEnvios}");

        return Informe;
    }

    // --- nuevos métodos para el TP5 ---
    public void AgregarListaCadetes(List<Cadete> nuevaLista)
    {
        cadetes = nuevaLista;
    }

    public void AgregarListaPedidos(List<Pedido> nuevaLista)
    {
        pedidos = nuevaLista;
    }

    public List<Pedido> ListaPedidos()
    {
        return pedidos;
    }

    public List<Cadete> ListaCadetes()
    {
        return cadetes;
    }
}
    