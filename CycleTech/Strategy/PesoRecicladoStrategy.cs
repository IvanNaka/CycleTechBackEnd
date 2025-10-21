namespace CycleTechAPI.Strategy
{
    public class PesoRecicladoStrategy: IReducaoLixoStrategy
    {
        public double CalcularReducao(double quantidadeKg)
        {
            return quantidadeKg; 
        }
    }
}
