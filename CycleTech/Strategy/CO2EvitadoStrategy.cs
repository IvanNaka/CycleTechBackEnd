namespace CycleTechAPI.Strategy
{
    public class CO2EvitadoStrategy : IReducaoLixoStrategy
    {
        public double CalcularReducao(double quantidadeKg)
        {
            return quantidadeKg * 1.5;
        }
    }
}
