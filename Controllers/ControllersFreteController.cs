using Trabalho_H1.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace Trabalho_H1.Controllers;

[ApiController]
[Route("api/[controller]")]
public class FreteController : ControllerBase
{
    private static readonly IReadOnlyDictionary<string, decimal> TarifaEstado =
        new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase)
        {
            ["SP"] = 50m,
            ["RJ"] = 60m,
            ["MG"] = 55m
        };

    private const decimal TarifaOutros = 70m;
    private const decimal TaxaPorCm3 = 0.01m;

    [HttpPost("calcular")]
    public ActionResult<object> Calcular([FromBody] FreteRequest req)
    {
        if (req is null) return BadRequest("Corpo da requisição ausente.");
        if (string.IsNullOrWhiteSpace(req.NomeProduto)) return BadRequest("Informe o Nome do produto.");
        if (req.AlturaCm <= 0 || req.LarguraCm <= 0 || req.ComprimentoCm <= 0) return BadRequest("Dimensões devem ser > 0.");
        if (string.IsNullOrWhiteSpace(req.UF) || req.UF.Length != 2) return BadRequest("UF inválida (use 2 letras).");

        var volumeCm3 = req.AlturaCm * req.LarguraCm * req.ComprimentoCm;

        var uf = req.UF.ToUpperInvariant();
        var tarifaEstado = TarifaEstado.TryGetValue(uf, out var valor) ? valor : TarifaOutros;

        var valorFrete = volumeCm3 * TaxaPorCm3 + tarifaEstado;

        return Ok(new
        {
            req.NomeProduto,
            req.PesoKg,
            Dimensoes = new { req.AlturaCm, req.LarguraCm, req.ComprimentoCm },
            UF = uf,
            VolumeCm3 = volumeCm3,
            TarifaEstado = tarifaEstado,
            TaxaPorCm3 = TaxaPorCm3,
            ValorFreteTotal = Math.Round(valorFrete, 2)
        });
    }
}
