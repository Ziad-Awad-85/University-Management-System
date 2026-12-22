using Moq;
using UniversityManagementSystem.DataAccess.Repositories.Central.Interfaces;
using UniversityManagementSystem.Model.Entities.Central;
using UniversityManagementSystem.Service.Services;

namespace UniversityManagementSystem.UnitTests.Services;

public class CollegeServiceTests
{
    private readonly Mock<ICollegeRepository> _collegeRepositoryMock;
    private readonly CollegeService _collegeService;

    public CollegeServiceTests()
    {
        _collegeRepositoryMock = new Mock<ICollegeRepository>();

        _collegeService = new CollegeService(
            _collegeRepositoryMock.Object
        );
    }

    [Fact]
    public async Task GetByCodeAsync_ExistingCode_ReturnsCollege()
    {
        // Arrange
        var college = new College
        {
            Name = "Faculty of Science",
            Code = "SCI",
            ConnectionStringKey = "ScienceDb"
        };

        _collegeRepositoryMock
            .Setup(x => x.GetByCodeAsNoTrackingAsync(
                "SCI",
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(college);

        // Act
        var result = await _collegeService.GetByCodeAsync("SCI");

        // Assert
        Assert.NotNull(result);
        Assert.Equal(college.Id, result.Id);
    }

    [Fact]
    public async Task GetByCodeAsync_NonExistingCode_ReturnsNull()
    {
        // Arrange
        _collegeRepositoryMock
            .Setup(x => x.GetByCodeAsNoTrackingAsync(
                "MED",
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((College?)null);

        // Act
        var result = await _collegeService.GetByCodeAsync("MED");

        // Assert
        Assert.Null(result);
    }

    [Theory]
    [InlineData("sci")]
    [InlineData(" SCI")]
    [InlineData("SCI ")]
    [InlineData(" sci ")]
    public async Task GetByCodeAsync_CodeWithDifferentCasingOrSpaces_NormalizesCode(
        string code)
    {
        // Arrange
        _collegeRepositoryMock
            .Setup(x => x.GetByCodeAsNoTrackingAsync(
                "SCI",
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new College
            {
                Name = "Faculty of Science",
                Code = "SCI",
                ConnectionStringKey = "ScienceDb"
            });

        // Act
        await _collegeService.GetByCodeAsync(code);

        // Assert
        _collegeRepositoryMock.Verify(
            x => x.GetByCodeAsNoTrackingAsync(
                "SCI",
                It.IsAny<CancellationToken>()),
            Times.Once
        );
    }
}