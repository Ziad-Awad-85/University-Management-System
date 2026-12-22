using Microsoft.Extensions.Configuration;
using UniversityManagementSystem.Model.Entities.Central;
using UniversityManagementSystem.Service.Services;

namespace UniversityManagementSystem.UnitTests.Services
{
    public class TenantConnectionResolverTests
    {
        private static College CreateCollege(bool isActive = true)
        {
            return new College
            {
                Name = "Faculty of Science",
                Code = "SCI",
                ConnectionStringKey = "ScienceDb",
                IsActive = isActive
            };
        }

        private static IConfiguration CreateConfiguration()
        {
            var settings = new Dictionary<string, string?>
            {
                ["ConnectionStrings:ScienceDb"] =
                    "Server=.;Database=ScienceDb;Trusted_Connection=True;"
            };

            return new ConfigurationBuilder()
                .AddInMemoryCollection(settings)
                .Build();
        }

        [Fact]
        public void GetConnectionString_NoCurrentCollege_ReturnsNull()
        {
            // Arrange
            var tenantProvider = new TenantProvider();

            var resolver = new TenantConnectionResolver(
                tenantProvider,
                CreateConfiguration()
            );

            // Act
            var result = resolver.GetConnectionString();

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public void GetConnectionString_InactiveCollege_ReturnsNull()
        {
            // Arrange
            var tenantProvider = new TenantProvider();

            tenantProvider.SetCurrentCollege(CreateCollege(isActive: false));

            var resolver = new TenantConnectionResolver(
                tenantProvider,
                CreateConfiguration()
            );

            // Act
            var result = resolver.GetConnectionString();

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public void GetConnectionString_ActiveCollege_ReturnsConnectionString()
        {
            // Arrange
            var tenantProvider = new TenantProvider();

            tenantProvider.SetCurrentCollege(CreateCollege());

            var resolver = new TenantConnectionResolver(
                tenantProvider,
                CreateConfiguration()
            );

            // Act
            var result = resolver.GetConnectionString();

            // Assert
            Assert.NotNull(result);

            Assert.Equal(
                "Server=.;Database=ScienceDb;Trusted_Connection=True;",
                result
            );
        }

        [Fact]
        public void GetConnectionString_ConnectionStringNotFound_ReturnsNull()
        {
            // Arrange
            var tenantProvider = new TenantProvider();

            tenantProvider.SetCurrentCollege(new College
            {
                Name = "Faculty of Medicine",
                Code = "MED",
                ConnectionStringKey = "MedicineDb",
                IsActive = true
            });

            var resolver = new TenantConnectionResolver(
                tenantProvider,
                CreateConfiguration()
            );

            // Act
            var result = resolver.GetConnectionString();

            // Assert
            Assert.Null(result);
        }
    }
}
