using Dominio.Servicos;
using Infraestrutura.Db;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using MinimalAPI.Dominio.Entidades;

namespace Teste.Domain.Servicos
{
    [TestClass]
    public class AdministradorServicoTeste
    {
        private DbContexto CriandoContextoDeTeste()
        {
            var builder = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.Testing.json", optional: false, reloadOnChange: true)
                .AddEnvironmentVariables();

            var configuration = builder.Build();

            return new DbContexto(configuration);
        }

        [TestMethod]
        public void TestandoSalvarAdministrador()
        {
            // Arrange
            var context = CriandoContextoDeTeste();
            context.Database.ExecuteSqlRaw("truncate table administradores");

            var adm = new Administrador();

            adm.Email = "teste@teste.com";
            adm.Senha = "senha123";
            adm.Perfil = "Adm";


            var administradorServico = new AdministradorServico(context);

            // Act
            administradorServico.Incluir(adm);

            // Assert
            Assert.AreEqual(1, administradorServico.Todos(1).Count());
        }
        
        [TestMethod]
        public void TestandoSalvarEBuscarAdministrador()
        {
            // Arrange
            var context = CriandoContextoDeTeste();
            context.Database.ExecuteSqlRaw("truncate table administradores");

            var adm = new Administrador();

            adm.Email = "teste@teste.com";
            adm.Senha = "senha123";
            adm.Perfil = "Adm";

            
            var administradorServico = new AdministradorServico(context);

            // Act
            administradorServico.Incluir(adm);
            var adm2 = administradorServico.BuscarPorId(adm.Id);
            if (adm2 == null)
            {
                Assert.Fail("Administrador não encontrado");
                return;
            }
            // Assert
            Assert.AreEqual(1, adm2.Id);
        }
    }
}