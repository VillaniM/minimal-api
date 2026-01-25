namespace MinimalAPI.Dominio.ModelViews
{
    public struct Home
    {
        public string Doc { get => "/swagger"; }

        public string Mensagem { get => "Welcome to the Minimal API!"; }
    }
}