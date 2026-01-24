using MinimalAPI.Dominio.Enuns;

namespace MinimalAPI.Dominio.DTOs;
    public class AdministradorDTO
    {
        public int Id { get; set; }
        public Perfil? Perfil { get; set; } = default!;
        public string Email { get; set; } = default!;
        public string Senha { get; set; } = default!;
        // Otros campos relevantes para el AdministradorDTO
    }
