using MinimalAPI.Dominio.Enuns;

namespace MinimalAPI.ModelViews
{
    public record AdministradorModelView
    {
        public int Id { get; set; }
        public string Email { get; set; } = default!;
        public String Perfil { get; set; } = default!;
    }
}