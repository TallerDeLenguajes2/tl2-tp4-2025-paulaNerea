using System.Text.Json.Serialization;
public enum EstadoPedido
{
    Entregado = 1,
    Cancelado = 2,
    EnProceso = 3
}

public class Pedido
{
    private int nro;
    private string obs;
    private Cliente cliente;
    private Cadete cadeteAsignado;
    private EstadoPedido estado;

    [JsonPropertyName("Nro")]
    public int Nro { get => nro; set => nro = value; }
    public string Obs { get => obs; set => obs = value; }
    public Cliente Cliente { get => cliente; set => cliente = value; }
    public EstadoPedido Estado { get => estado; set => estado = value; }
    public Cadete CadeteAsignado { get => cadeteAsignado; set => cadeteAsignado = value; }

    public Pedido()
    {
    }

    public Pedido(int nro, string obs, string nombreCliente, string direccionCliente, string telefonoCliente, string datosCliente)
    {
        this.nro = nro;
        this.obs = obs;
        cliente = new Cliente(nombreCliente, direccionCliente, telefonoCliente, datosCliente);
        cadeteAsignado = null;
        estado = EstadoPedido.EnProceso;
    }

    public void CambiarEstado(int valor)
    {
        estado = (EstadoPedido)valor;
    }

    public string InfoPedido()
    {
        string nombreCadete = cadeteAsignado != null ? cadeteAsignado.Nombre : "Sin Asignar";
        return $"Pedido Nro: {nro} - Obs: {obs} - Estado: {estado} - Cadete: {nombreCadete}";
    }     

}