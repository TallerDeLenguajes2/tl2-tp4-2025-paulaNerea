
// ● [Put] AsignarPedido(int idPedido, int idCadete)
// ● [Put] CambiarEstadoPedido(int idPedido,int NuevoEstado)
// ● [Put] CambiarCadetePedido(int idPedido,int idNuevoCadete)
using Microsoft.AspNetCore.Mvc;

namespace tl2_tp4_2025_paulaNerea.Controllers;

[ApiController]
[Route("api/cadeteria")]
public class CadeteriaController : ControllerBase
{
    private static Cadeteria miCadeteria = new Cadeteria("Mi Cadeteria", "123");


    private readonly ILogger<CadeteriaController> _logger;

    public CadeteriaController(ILogger<CadeteriaController> logger)
    {
        _logger = logger;
    }

    [HttpGet("GetPedidos")]
    public ActionResult<List<Pedido>> GetPedidos()
    {
        return miCadeteria.Pedidos;
    }

    [HttpGet("GetCadetes")]
    public IEnumerable<Cadete> GetCadetes()
    {
        return miCadeteria.Cadetes;
    }

    [HttpGet("GetInforme")]
    public ActionResult<Informe> GetInforme()
    {
        Informe miInforme = new Informe(
            "--- INFORME FINAL ---", miCadeteria.InformeFinal()
        );
        return Ok(miInforme);
    }

    [HttpPost("AgregarPedido")]
    public IActionResult AgregarPedido([FromBody] Pedido pedido)
    {
        miCadeteria.CargarPedido(
            pedido.Nro, pedido.Obs, pedido.Cliente.Nombre, pedido.Cliente.Direccion, pedido.Cliente.Telefono, pedido.Cliente.Datos
        );
        return Ok("Pedido Cargado con Éxito");
    }

    [HttpPut("AsignarPedido")]
    public IActionResult AsignarPedido(int idCadete, int nroPedido) {
        bool asignado = miCadeteria.AsignarPedido(idCadete, nroPedido);
        if (asignado)
        {
            return Ok("Pedido Asignado con Exito.");
        }else
        {
            return Ok("ERROR - el Pedido o el Cadete no existen en el sistema.");
        }
        
    }
}
