using Microsoft.AspNetCore.Mvc;

namespace tl2_tp4_2025_paulaNerea.Controllers;

[ApiController]
[Route("[controller]")] 
public class CadeteriaController : ControllerBase 
{
    private Cadeteria cadeteria;
    private accesoDatosCadeteria ADCadeteria;
    private accesoDatosCadetes ADCadetes;
    private accesoDatosPedidos ADPedidos;
    public CadeteriaController()
    {
        ADCadeteria = new accesoDatosCadeteria();
        ADCadetes = new accesoDatosCadetes();
        ADPedidos = new accesoDatosPedidos();

        cadeteria = ADCadeteria.Obtener();
        cadeteria.AgregarListaCadetes(ADCadetes.Obtener());
        cadeteria.AgregarListaPedidos(ADPedidos.Obtener());
    } 

    [HttpGet("GetPedidos")]
    public ActionResult<List<Pedido>> GetPedidos()
    {
        return cadeteria.Pedidos;
    }

    [HttpGet("GetCadetes")]
    public IEnumerable<Cadete> GetCadetes()
    {
        return cadeteria.Cadetes;
    }

    [HttpGet("GetInforme")]
    public ActionResult<Informe> GetInforme()
    {
        Informe miInforme = new Informe(
            "--- INFORME FINAL ---", cadeteria.InformeFinal()
        );
        return Ok(miInforme);
    }

    [HttpPost("AgregarPedido")]
    public IActionResult AgregarPedido([FromBody] Pedido pedido)
    {
        cadeteria.CargarPedido(
            pedido.Nro, pedido.Obs, pedido.Cliente.Nombre, pedido.Cliente.Direccion, pedido.Cliente.Telefono, pedido.Cliente.Datos
        );
        return Ok("Pedido Cargado con Éxito");
    }

    [HttpPut("AsignarPedido")]
    public IActionResult AsignarPedido(int idCadete, int nroPedido)
    {
        bool asignado = cadeteria.AsignarPedido(idCadete, nroPedido);
        if (asignado)
        {
            return Ok("Pedido Asignado con Exito.");
        }
        else
        {
            return BadRequest("ERROR - el Pedido o el Cadete no Existen en el Sistema.");
        }

    }

    [HttpPut("CambiarEstadoPedido")]
    public IActionResult CambiarEstadoPedido(int idPedido, int NuevoEstado)
    {
        // Agregar control al recibir no enteros
        Pedido buscado = cadeteria.BuscarPedido(idPedido);
        if (buscado != null)
        {
            buscado.CambiarEstado(NuevoEstado);
            return Ok("Se Cambio el Estado del Pedido.");
        }
        else
        {
            return BadRequest("ERROR - el Pedido No Existe en el Sistema.");
        }
    }

    [HttpPut("CambiarCadetePedido")]
    public IActionResult CambiarCadetePedido(int idPedido, int idNuevoCadete)
    {
        bool reasignado = cadeteria.AsignarPedido(idNuevoCadete, idPedido);
        if (reasignado)
        {
            return Ok("Pedido re-asignado con Exito.");
        }
        else
        {
            return BadRequest("ERROR - el Pedido o el Cadete no Existen en el Sistema.");
        }

    }
}

// [ApiController]
// [Route("api/cadeteria")]
// public class CadeteriaController : ControllerBase
// {
//     private static Cadeteria miCadeteria = new Cadeteria("Mi Cadeteria", "123");
//     private readonly ILogger<CadeteriaController> _logger;

//     public CadeteriaController(ILogger<CadeteriaController> logger)
//     {
//         _logger = logger;
//     }