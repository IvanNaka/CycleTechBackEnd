using Microsoft.AspNetCore.Mvc;
using CycleTechAPI.Strategy;

namespace CycleTechAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CalculadoraController : ControllerBase
    {
        [HttpGet("peso-reciclado")]
        public ActionResult<double> CalcularPesoReciclado([FromQuery] double quantidadeKg)
        {
            var calculadora = new CalculadoraReducaoLixo();
            calculadora.DefinirStrategy(new PesoRecicladoStrategy());
            var resultado = calculadora.Calcular(quantidadeKg);
            return Ok(resultado);
        }
        [HttpGet("co2-evitado")]
        public ActionResult<double> CalcularCO2Evitado([FromQuery] double quantidadeKg)
        {
            var calculadora = new CalculadoraReducaoLixo();
            calculadora.DefinirStrategy(new CO2EvitadoStrategy());
            var resultado = calculadora.Calcular(quantidadeKg);
            return Ok(resultado);
        }

        [HttpGet("energia-economizada")]
        public ActionResult<double> CalcularEnergiaEconomizada([FromQuery] double quantidadeKg)
        {
            var calculadora = new CalculadoraReducaoLixo();
            calculadora.DefinirStrategy(new EnergiaEconomizadaStrategy());
            var resultado = calculadora.Calcular(quantidadeKg);
            return Ok(resultado);
        }
    }
}