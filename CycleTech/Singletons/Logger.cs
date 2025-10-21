namespace CycleTechAPI.Singletons
{
    public sealed class Logger
    {
        private static Logger _instancia;
        private static readonly object _lock = new object();

        private Logger() { }

        public static Logger Instancia
        {
            get
            {
                lock (_lock)
                {
                    if (_instancia == null)
                    {
                        _instancia = new Logger();
                    }
                    return _instancia;
                }
            }
        }

        public void Log(string mensagem)
        {
            Console.WriteLine($"[{DateTime.Now}] {mensagem}");
        }
    }
}
