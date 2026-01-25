using MinimalAPI.Dominio.Entidades;
using MinimalAPI.Dominio.Interfaces;

namespace Teste.Mocks
{
    public class VeiculoServicoMock : IVeiculoServico
    {
        private static List<Veiculo> veiculos = new List<Veiculo>();
        public void Apagar(Veiculo veiculo)
        {
            veiculos.Remove(veiculo);
            return;
        }

        public void Atualizar(int id, Veiculo veiculo)
        {
            var veiculoExistente = veiculos.Find(v => v.Id == id);
            if (veiculoExistente != null)
            {
                veiculoExistente.Nome = veiculo.Nome;
                veiculoExistente.Marca = veiculo.Marca;
                veiculoExistente.Ano = veiculo.Ano;
            }
            return;
        }

        public Veiculo? BuscarPorId(int id)
        {
            return veiculos.Find(v => v.Id == id);
        }

        public void Incluir(Veiculo veiculo)
        {
            veiculo.Id = veiculos.Count + 1;
            veiculos.Add(veiculo);

            return;
        }

        public List<Veiculo> Todos(int? pagina = 1, string? nome = null, string? marca = null)
        {
            return veiculos;
        }
    }
}