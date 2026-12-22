using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Moq;
using UniversityManagementSystem.Service.Services;
using UniversityManagementSystem.Service.Services.Interfaces;

namespace UniversityManagementSystem.UnitTests.Services
{
    public class TenantDbContextFactoryTests
    {
        private readonly Mock<ITenantConnectionResolver> _resolverMock;
        private readonly TenantDbContextFactory _factory;

        public TenantDbContextFactoryTests()
        {
            _resolverMock = new Mock<ITenantConnectionResolver>();

            _factory = new TenantDbContextFactory(
                _resolverMock.Object
            );
        }

        [Fact]
        public void CreateDbContext_ValidConnectionString_CreatesContext()
        {
            // Arrange
            const string connectionString =
                "Server=.;Database=UniversityManagementSystem_ScienceDB;Trusted_Connection=True;TrustServerCertificate=True;";

            _resolverMock
                .Setup(x => x.GetConnectionString())
                .Returns(connectionString);

            // Act
            using var context = _factory.CreateDbContext();

            // Assert
            Assert.NotNull(context);

            var expected = new SqlConnectionStringBuilder(connectionString);
            var actual = new SqlConnectionStringBuilder(
                context.Database.GetConnectionString()
            );

            Assert.Equal(expected.DataSource, actual.DataSource);
            Assert.Equal(expected.InitialCatalog, actual.InitialCatalog);
            Assert.Equal(expected.IntegratedSecurity, actual.IntegratedSecurity);
            Assert.Equal(expected.TrustServerCertificate, actual.TrustServerCertificate);

            Assert.Equal(
                "Microsoft.EntityFrameworkCore.SqlServer",
                context.Database.ProviderName
            );
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public void CreateDbContext_InvalidConnectionString_ThrowsException(
            string? connectionString)
        {
            // Arrange
            _resolverMock
                .Setup(x => x.GetConnectionString())
                .Returns(connectionString);

            // Act & Assert
            var exception = Assert.Throws<InvalidOperationException>(
                () => _factory.CreateDbContext()
            );

            Assert.Equal(
                "Tenant connection string was not found.",
                exception.Message
            );
        }
    }
}
