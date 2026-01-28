using FluentAssertions;
using Moq;
using TaskTracker.Application.DTOs;
using TaskTracker.Application.Exceptions;
using TaskTracker.Application.Interfaces;
using TaskTracker.Application.Services;
using TaskTracker.Domain.Entities;
using Xunit;

namespace TaskTracker.Tests.Services;

public class AuthServiceTests
{
    private const string TestIpAddress = "127.0.0.1";

    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly Mock<ITokenService> _tokenServiceMock;
    private readonly AuthService _service;

    public AuthServiceTests()
    {
        _unitOfWorkMock = new Mock<IUnitOfWork>();
        _tokenServiceMock = new Mock<ITokenService>();
        _service = new AuthService(_unitOfWorkMock.Object, _tokenServiceMock.Object);
    }

    [Fact]
    public async Task RegisterAsync_WithValidData_ReturnsAuthResponse()
    {
        // Arrange
        var registerDto = new RegisterUserDto
        {
            Email = "test@example.com",
            Password = "Password123!",
            FirstName = "John",
            LastName = "Doe"
        };

        _unitOfWorkMock
            .Setup(x => x.Users.GetByEmailAsync(registerDto.Email))
            .ReturnsAsync((User?)null);

        _unitOfWorkMock
            .Setup(x => x.Users.AddAsync(It.IsAny<User>()))
            .ReturnsAsync((User u) => u);

        _unitOfWorkMock
            .Setup(x => x.SaveChangesAsync())
            .ReturnsAsync(1);

        _tokenServiceMock
            .Setup(x => x.GenerateAccessToken(It.IsAny<User>()))
            .Returns("test-token");

        // Act
        var result = await _service.RegisterAsync(registerDto, TestIpAddress);

        // Assert
        result.Should().NotBeNull();
        result.Token.Should().Be("test-token");
        result.User.Email.Should().Be(registerDto.Email);
        result.User.FirstName.Should().Be(registerDto.FirstName);
        result.User.LastName.Should().Be(registerDto.LastName);

        _unitOfWorkMock.Verify(x => x.Users.AddAsync(It.IsAny<User>()), Times.Once);
        _unitOfWorkMock.Verify(x => x.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task RegisterAsync_WithExistingEmail_ThrowsValidationException()
    {
        // Arrange
        var registerDto = new RegisterUserDto
        {
            Email = "existing@example.com",
            Password = "Password123!",
            FirstName = "John",
            LastName = "Doe"
        };

        var existingUser = new User
        {
            Id = Guid.NewGuid(),
            Email = registerDto.Email
        };

        _unitOfWorkMock
            .Setup(x => x.Users.GetByEmailAsync(registerDto.Email))
            .ReturnsAsync(existingUser);

        // Act & Assert
        await Assert.ThrowsAsync<ValidationException>(
            () => _service.RegisterAsync(registerDto, TestIpAddress));
    }

    [Fact]
    public async Task RegisterAsync_WithShortPassword_ThrowsValidationException()
    {
        // Arrange
        var registerDto = new RegisterUserDto
        {
            Email = "test@example.com",
            Password = "12345",
            FirstName = "John",
            LastName = "Doe"
        };

        _unitOfWorkMock
            .Setup(x => x.Users.GetByEmailAsync(registerDto.Email))
            .ReturnsAsync((User?)null);

        // Act & Assert
        await Assert.ThrowsAsync<ValidationException>(
            () => _service.RegisterAsync(registerDto, TestIpAddress));
    }

    [Fact]
    public async Task LoginAsync_WithValidCredentials_ReturnsAuthResponse()
    {
        // Arrange
        var loginDto = new LoginDto
        {
            Email = "test@example.com",
            Password = "Password123!"
        };

        var user = new User
        {
            Id = Guid.NewGuid(),
            Email = loginDto.Email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(loginDto.Password),
            FirstName = "John",
            LastName = "Doe",
            IsActive = true
        };

        _unitOfWorkMock
            .Setup(x => x.Users.GetByEmailAsync(loginDto.Email))
            .ReturnsAsync(user);

        _tokenServiceMock
            .Setup(x => x.GenerateAccessToken(user))
            .Returns("test-token");

        // Act
        var result = await _service.LoginAsync(loginDto, TestIpAddress);

        // Assert
        result.Should().NotBeNull();
        result.Token.Should().Be("test-token");
        result.User.Email.Should().Be(user.Email);
    }

    [Fact]
    public async Task LoginAsync_WithInvalidCredentials_ThrowsUnauthorizedException()
    {
        // Arrange
        var loginDto = new LoginDto
        {
            Email = "test@example.com",
            Password = "WrongPassword"
        };

        _unitOfWorkMock
            .Setup(x => x.Users.GetByEmailAsync(loginDto.Email))
            .ReturnsAsync((User?)null);

        // Act & Assert
        await Assert.ThrowsAsync<UnauthorizedException>(
            () => _service.LoginAsync(loginDto, TestIpAddress));
    }
}
