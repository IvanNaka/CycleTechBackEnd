namespace CycleTechAPI.Strategy
{
    public class EnergiaEconomizadaStrategy : IReducaoLixoStrategy
    {
        public double CalcularReducao(double quantidadeKg)
        {
            return quantidadeKg * 2.3; 
        }
    }
}
