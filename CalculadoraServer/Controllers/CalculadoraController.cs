using Microsoft.AspNetCore.Mvc;

namespace CalculadoraServer.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CalculadoraController : ControllerBase
{
    // Historial en memoria: Clave = UsuarioID, Valor = Lista de sus cálculos
    private static readonly Dictionary<string, List<string>> _historial = new();

    [HttpGet("suma")]
    public IActionResult Sumar(double a, double b, string id) => Calcular(a, b, id, (x, y) => x + y, "+");

    [HttpGet("resta")]
    public IActionResult Restar(double a, double b, string id) => Calcular(a, b, id, (x, y) => x - y, "-");

    [HttpGet("multiplicacion")]
    public IActionResult Multiplicar(double a, double b, string id) => Calcular(a, b, id, (x, y) => x * y, "*");

    [HttpGet("division")]
    public IActionResult Dividir(double a, double b, string id)
    {
        if (b == 0) return BadRequest("Error: No se puede dividir por cero.");
        return Calcular(a, b, id, (x, y) => x / y, "/");
    }

    [HttpGet("raiz")]
    public IActionResult Raiz(double a, string id)
    {
        if (a < 0) return BadRequest("Error: No existe raíz cuadrada de números negativos en reales.");
        double resultado = Math.Sqrt(a);
        GuardarEnHistorial(id, $"√{a} = {resultado}");
        return Ok(resultado);
    }

    [HttpGet("historial")]
    public IActionResult ObtenerHistorial(string id)
    {
        if (_historial.ContainsKey(id)) return Ok(_historial[id]);
        return NotFound("No se encontró historial para este usuario.");
    }

    // Método para ahorrar código al registrar las operaciones
    private IActionResult Calcular(double a, double b, string id, Func<double, double, double> operacion, string simbolo)
    {
        double resultado = operacion(a, b);
        GuardarEnHistorial(id, $"{a} {simbolo} {b} = {resultado}");
        return Ok(resultado);
    }

    private void GuardarEnHistorial(string id, string registro)
    {
        if (!_historial.ContainsKey(id)) _historial[id] = new List<string>();
        _historial[id].Add(registro);
    }
}