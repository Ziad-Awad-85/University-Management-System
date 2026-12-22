using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using UniversityManagementSystem.DataAccess.Contexts;
using UniversityManagementSystem.DataAccess.Repositories.Central;
using UniversityManagementSystem.Model.Entities.Central;

namespace UniversityManagementSystem.UnitTests.Services
{
    public class CollegeRepositoryTests
    {
        private static async Task<TestDatabase> CreateDatabaseAsync()
        {
            var connection = new SqliteConnection("Data Source=:memory:");
            await connection.OpenAsync();

            var options = new DbContextOptionsBuilder<CentralDbContext>()
                .UseSqlite(connection)
                .Options;

            var context = new CentralDbContext(options);

            await context.Database.EnsureCreatedAsync();

            return new TestDatabase(connection, context);
        }

        private static College CreateCollege()
        {
            return new College
            {
                Name = "Faculty of Science",
                Code = "SCI",
                ConnectionStringKey = "ScienceDb"
            };
        }

        [Fact]
        public async Task GetByCodeAsNoTrackingAsync_ExistingCode_ReturnsCollege()
        {
            // Arrange
            await using var database = await CreateDatabaseAsync();

            var college = CreateCollege();

            database.Context.Colleges.Add(college);
            await database.Context.SaveChangesAsync();

            var repository = new CollegeRepository(database.Context);

            // Act
            var result = await repository.GetByCodeAsNoTrackingAsync("SCI");

            // Assert
            Assert.NotNull(result);
            Assert.Equal(college.Id, result.Id);
        }

        [Fact]
        public async Task GetByCodeAsNoTrackingAsync_NonExistingCode_ReturnsNull()
        {
            // Arrange
            await using var database = await CreateDatabaseAsync();

            var repository = new CollegeRepository(database.Context);

            // Act
            var result = await repository.GetByCodeAsNoTrackingAsync("MED");

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task GetByCodeAsNoTrackingAsync_ReturnedEntity_IsNotTracked()
        {
            // Arrange
            await using var database = await CreateDatabaseAsync();

            var college = CreateCollege();

            database.Context.Colleges.Add(college);
            await database.Context.SaveChangesAsync();

            // Clear tracked entities from seeding.
            database.Context.ChangeTracker.Clear();

            var repository = new CollegeRepository(database.Context);

            // Act
            var result = await repository.GetByCodeAsNoTrackingAsync("SCI");

            // Assert
            Assert.NotNull(result);

            Assert.Equal(
                EntityState.Detached,
                database.Context.Entry(result).State
            );
        }

        [Fact]
        public async Task GetByIdAsNoTrackingAsync_ExistingId_ReturnsCollege()
        {
            // Arrange
            await using var database = await CreateDatabaseAsync();

            var college = CreateCollege();

            database.Context.Colleges.Add(college);
            await database.Context.SaveChangesAsync();

            var repository = new CollegeRepository(database.Context);

            // Act
            var result = await repository.GetByIdAsNoTrackingAsync(college.Id);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(college.Id, result.Id);
        }

        [Fact]
        public async Task GetByIdAsNoTrackingAsync_NonExistingId_ReturnsNull()
        {
            // Arrange
            await using var database = await CreateDatabaseAsync();

            var repository = new CollegeRepository(database.Context);

            // Act
            var result = await repository.GetByIdAsNoTrackingAsync(Guid.NewGuid());

            // Assert
            Assert.Null(result);
        }

        private sealed class TestDatabase(
            SqliteConnection connection,
            CentralDbContext context) : IAsyncDisposable
        {
            public CentralDbContext Context { get; } = context;

            public async ValueTask DisposeAsync()
            {
                await Context.DisposeAsync();
                await connection.DisposeAsync();
            }
        }
    }
}
