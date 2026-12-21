using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using UniversityManagementSystem.DataAccess.Contexts;
using UniversityManagementSystem.Model.Entities.Central;
using UniversityManagementSystem.Service.Services;

namespace UniversityManagementSystem.UnitTests.Services;

public class CollegeServiceTests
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
            ConnectionStringKey = "ScienceDb",
            IsActive = true
        };
    }

    [Fact]
    public async Task GetByCodeAsync_ExistingCode_ReturnsCollege()
    {
        // Arrange
        await using var database = await CreateDatabaseAsync();

        var college = CreateCollege();

        database.Context.Colleges.Add(college);
        await database.Context.SaveChangesAsync();

        var service = new CollegeService(database.Context);

        // Act
        var result = await service.GetByCodeAsync("SCI");

        // Assert
        Assert.NotNull(result);
        Assert.Equal(college.Id, result.Id);
        Assert.Equal("SCI", result.Code);
    }

    [Fact]
    public async Task GetByCodeAsync_NonExistingCode_ReturnsNull()
    {
        // Arrange
        await using var database = await CreateDatabaseAsync();

        var service = new CollegeService(database.Context);

        // Act
        var result = await service.GetByCodeAsync("MED");

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task GetByCodeAsync_LowercaseCode_ReturnsCollege()
    {
        // Arrange
        await using var database = await CreateDatabaseAsync();

        var college = CreateCollege();

        database.Context.Colleges.Add(college);
        await database.Context.SaveChangesAsync();

        var service = new CollegeService(database.Context);

        // Act
        var result = await service.GetByCodeAsync("sci");

        // Assert
        Assert.NotNull(result);
        Assert.Equal(college.Id, result.Id);
    }

    [Fact]
    public async Task GetByCodeAsync_CodeWithSpaces_ReturnsCollege()
    {
        // Arrange
        await using var database = await CreateDatabaseAsync();

        var college = CreateCollege();

        database.Context.Colleges.Add(college);
        await database.Context.SaveChangesAsync();

        var service = new CollegeService(database.Context);

        // Act
        var result = await service.GetByCodeAsync(" SCI ");

        // Assert
        Assert.NotNull(result);
        Assert.Equal(college.Id, result.Id);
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