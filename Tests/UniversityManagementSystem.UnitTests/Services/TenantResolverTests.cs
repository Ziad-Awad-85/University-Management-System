using Moq;
using UniversityManagementSystem.Model.Entities.Central;
using UniversityManagementSystem.Service.Services;
using UniversityManagementSystem.Service.Services.Interfaces;

namespace UniversityManagementSystem.UnitTests.Services;

public class TenantResolverTests
{
    private readonly Mock<ICollegeService> _collegeServiceMock;
    private readonly Mock<ITenantProvider> _tenantProvider;
    private readonly TenantResolver _tenantResolver;

    public TenantResolverTests()
    {
        _collegeServiceMock = new Mock<ICollegeService>();
        _tenantProvider = new Mock<ITenantProvider>();

        _tenantResolver = new TenantResolver(
            _tenantProvider.Object,
            _collegeServiceMock.Object
        );
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    [InlineData("ABC")]
    [InlineData("ABC-2025")]
    [InlineData("ABC-20A5-123")]
    [InlineData("-2025-123")]
    [InlineData("ABC--123")]
    [InlineData("ABC-2025-")]
    public async Task ResolveAsync_InvalidStudentCode_ReturnsNull(
    string? studentCode)
    {
        // Act
        var result = await _tenantResolver.ResolveAsync(studentCode!);

        // Assert
        Assert.Null(result);

        _collegeServiceMock.Verify(
            x => x.GetByCodeAsync(
                It.IsAny<string>(),
                It.IsAny<CancellationToken>()),
            Times.Never
        );
    }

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

    [Fact]
    public async Task ResolveAsync_ValidStudentCode_ReturnsCollege()
    {
        // Arrange
        var college = CreateCollege();

        _collegeServiceMock
            .Setup(x => x.GetByCodeAsync(
                "SCI",
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(college);

        // Act
        var result = await _tenantResolver.ResolveAsync("SCI-2025-123");

        // Assert
        Assert.NotNull(result);
        Assert.Equal(college.Id, result.Id);

        _collegeServiceMock.Verify(
            x => x.GetByCodeAsync(
                "SCI",
                It.IsAny<CancellationToken>()),
            Times.Once
        );
    }

    [Fact]
    public async Task ResolveAsync_CollegeNotFound_ReturnsNull()
    {
        // Arrange
        _collegeServiceMock
            .Setup(x => x.GetByCodeAsync(
                "SCI",
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((College?)null);

        // Act
        var result = await _tenantResolver.ResolveAsync("SCI-2025-123");

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task ResolveAsync_InactiveCollege_ReturnsNull()
    {
        // Arrange
        var college = CreateCollege(isActive: false);

        _collegeServiceMock
            .Setup(x => x.GetByCodeAsync(
                "SCI",
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(college);

        // Act
        var result = await _tenantResolver.ResolveAsync("SCI-2025-123");

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task ResolveAsync_StudentCodeWithSpaces_ResolvesCorrectly()
    {
        // Arrange
        var college = CreateCollege();

        _collegeServiceMock
            .Setup(x => x.GetByCodeAsync(
                "SCI",
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(college);

        // Act
        var result = await _tenantResolver.ResolveAsync(" SCI - 2025 - 123 ");

        // Assert
        Assert.NotNull(result);

        _collegeServiceMock.Verify(
            x => x.GetByCodeAsync(
                "SCI",
                It.IsAny<CancellationToken>()),
            Times.Once
        );
    }
}