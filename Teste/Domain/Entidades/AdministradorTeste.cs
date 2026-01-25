using MinimalAPI.Dominio.Entidades;

namespace Testes.Domain.Entidades
{
    [TestClass]
    public class AdministradorTeste
    {
        //testa os getters e setters da classe Administrador para validar estrutura da entidade
        [TestMethod]
        public void TestarGetSetPropriedades()
        {
            // Arrange
            var adm = new Administrador();

            // Act
            adm.Id = 1;
            adm.Email = "teste@teste.com";
            adm.Senha = "senha123";
            adm.Perfil = "Adm";

            // Assert
            Assert.AreEqual(1, adm.Id);
            Assert.AreEqual("teste@teste.com", adm.Email);
            Assert.AreEqual("senha123", adm.Senha);
            Assert.AreEqual("Adm", adm.Perfil);
        }
    }
}