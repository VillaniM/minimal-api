using MinimalAPI.Dominio.DTOs;
using MinimalAPI.Dominio.Entidades;
using MinimalAPI.Dominio.Interfaces;

namespace Teste.Mocks
{
    public class AdministradorServicoMock : IAdministradorServico
    {
        private static List<Administrador> administradores = new List<Administrador>()
        {
            new Administrador { Id = 1, Email = "teste@teste.com", Senha = "senha123", Perfil = "Adm" },
            new Administrador { Id = 2, Email = "teste@123", Senha = "teste123", Perfil = "Usuario" }
        };
        public Administrador? BuscarPorId(int id)
        {
            return administradores.Find(a => a.Id == id);
        }

        public Administrador Incluir(Administrador administrador)
        {
            administrador.Id = administradores.Count + 1;
            administradores.Add(administrador);
            return administrador;
        }

        public Administrador? Login(LoginDTO login)
        {
            return administradores.Find(a => a.Email == login.Email && a.Senha == login.Password);
        }

        public List<Administrador> Todos(int? pagina)
        {
            return administradores;
        }
    }
}