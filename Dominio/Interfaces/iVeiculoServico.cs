

using MinimalAPI.Dominio.DTOs;
using MinimalAPI.Dominio.Entidades;

namespace MinimalAPI.Dominio.Interfaces
{
    public interface IVeiculoServico
    {
        List<Veiculo> Todos(int? pagina = 1, string? nome = null, string? marca = null);
        Veiculo? BuscarPorId(int id);

        void Incluir(Veiculo veiculo);

        void Atualizar(int id, Veiculo veiculo);

        void Apagar(Veiculo veiculo);
    }
}