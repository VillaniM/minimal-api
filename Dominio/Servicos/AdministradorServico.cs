using Infraestrutura.Db;
using MinimalAPI.Dominio.DTOs;
using MinimalAPI.Dominio.Entidades;
using MinimalAPI.Dominio.Interfaces;

namespace Dominio.Servicos
{
    public class AdministradorServico : IAdministradorServico
    {
        private readonly DbContexto _contexto;

        public AdministradorServico(DbContexto contexto)
        {
            _contexto = contexto;
        }

        public Administrador Incluir(Administrador administrador)
        {
            _contexto.Administradores.Add(administrador);
            _contexto.SaveChanges();
            return administrador;
        }

        public Administrador? Login(LoginDTO login)
        {
            var adm = _contexto.Administradores.Where(a => a.Email == login.Email && a.Senha == login.Password).FirstOrDefault();
            return adm;
        }

        public List<Administrador> Todos(int? pagina)
        {
            var query = _contexto.Administradores.AsQueryable();

            int tamanhoPagina = 10;

            if (pagina != null)
            {
                query = query.Skip(((int)pagina - 1) * tamanhoPagina).Take(tamanhoPagina);
            }

            return query.ToList();
        }
        
        public Administrador? BuscarPorId(int id)
        {
            return _contexto.Administradores.Find(id);
        }
    }
}