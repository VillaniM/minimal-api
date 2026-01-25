using System.Text;
using System.Text.Json;
using MinimalAPI.Dominio.DTOs;
using MinimalAPI.Dominio.ModelViews;
using Teste.Helpers;

namespace Teste.Requests
{
    [TestClass]
    public class AdministradorServicoTeste
    {
        [ClassInitialize]
        public static void ClassInit(TestContext context)
        {
            Setup.ClassInit(context);
        }

        [ClassCleanup]
        public static void ClassCleanup()
        {
            Setup.ClassCleanup();
        }

        [TestMethod]
        public async Task TestarGetSetPropriedades()
        {
            // Arrange
            var login = new LoginDTO
            {
                Email = "teste@teste.com",
                Password = "senha123"
            };
            var content = new StringContent(JsonSerializer.Serialize(login), Encoding.UTF8, "application/json");
            
            // Act
            var response = await Setup.client.PostAsync("/administradores/login", content);

            // Assert
            Assert.AreEqual(200, (int)response.StatusCode);

            var result = await response.Content.ReadAsStringAsync();
            var admLogado = JsonSerializer.Deserialize<AdministradorLogado>(result, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            Assert.IsNotNull(admLogado?.Email ?? "");
            Assert.IsNotNull(admLogado?.Perfil ?? "");
            Assert.IsNotNull(admLogado?.Token?? "");
        }
    }
}