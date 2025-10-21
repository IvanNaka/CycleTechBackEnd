namespace CycleTechAPI.Strategy
{
    public class CalculadoraReducaoLixo
    {
        private IReducaoLixoStrategy _strategy;

        public void DefinirStrategy(IReducaoLixoStrategy strategy)
        {
            _strategy = strategy;
        }

        public double Calcular(double quantidadeKg)
        {
            if (_strategy == null)
                throw new InvalidOperationException("Defina uma estratégia antes do cálculo");

            return _strategy.CalcularReducao(quantidadeKg);
        }
    }
}
