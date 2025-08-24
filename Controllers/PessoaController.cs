using Trabalho_H1.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace Trabalho_H1.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PessoaController : ControllerBase
{
    [HttpPost("calcular-imc")]
    public ActionResult<object> CalcularImc([FromBody] PessoaDto pessoa)
    {
        if (pessoa is null)
            return BadRequest("Corpo da requisição ausente.");

        if (string.IsNullOrWhiteSpace(pessoa.Nome))
            return BadRequest("Informe o Nome.");

        if (pessoa.PesoKg <= 0 || pessoa.AlturaM <= 0)
            return BadRequest("Peso e Altura devem ser maiores que zero.");

        var imc = pessoa.PesoKg / (pessoa.AlturaM * pessoa.AlturaM);
        var classificacao = ClassificarImc(imc);

        return Ok(new
        {
            pessoa.Nome,
            pessoa.PesoKg,
            pessoa.AlturaM,
            IMC = Math.Round(imc, 2),
            Classificacao = classificacao
        });
    }

    [HttpGet("consulta-tabela-imc")]
    public ActionResult<object> ConsultaTabelaImc([FromQuery] double imc)
    {
        if (imc <= 0)
            return BadRequest("Informe um IMC válido (> 0).");

        var classificacao = ClassificarImc(imc);
        return Ok(new
        {
            IMC = Math.Round(imc, 2),
            Classificacao = classificacao
        });
    }

    private static string ClassificarImc(double imc)
    {
        if (imc < 18.5) return "Abaixo do peso";
        if (imc < 25.0) return "Peso normal";
        if (imc < 30.0) return "Sobrepeso";
        if (imc < 35.0) return "Obesidade I";
        if (imc < 40.0) return "Obesidade II";
        return "Obesidade III";
    }
}
