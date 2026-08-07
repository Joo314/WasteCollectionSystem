using Moq;
using FluentAssertions;
using WasteCollection.BLL.Services;
using WasteCollection.Domain.Entities;
using WasteCollection.Domain.DTOs;
using WasteCollectoin.DAL.Repositories;
using Microsoft.Extensions.Configuration;
using Microsoft.AspNetCore.Identity;
using MockQueryable.Moq;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace WasteCollection.Tests
{
    public class AuthServiceTests
    {
        private readonly Mock<IGenericRepository<User>> _userRepoMock;
        private readonly Mock<IGenericRepository<Vendor>> _vendorRepoMock;
        private readonly Mock<IConfiguration> _configMock;
        private readonly AuthService _sut;

        public AuthServiceTests()
        {
            _userRepoMock = new Mock<IGenericRepository<User>>();
            _vendorRepoMock = new Mock<IGenericRepository<Vendor>>();
            _configMock = new Mock<IConfiguration>();

            _configMock.Setup(c => c["JWT:Key"]).Returns("ThisIsASecretKeyForTestingPurposesOnly123");
            _configMock.Setup(c => c["JWT:Issuer"]).Returns("TestIssuer");
            _configMock.Setup(c => c["JWT:Audience"]).Returns("TestAudience");
            _configMock.Setup(c => c["JWT:DurationInMinutes"]).Returns("60");

            _sut = new AuthService(_userRepoMock.Object, _vendorRepoMock.Object, _configMock.Object);
        }

        #region RegisterAsync

        [Fact]
        public async Task RegisterAsync_CitizenWithNewEmail_ReturnsTokenAndDoesNotCreateVendor()
        {
            var emptyUsers = new List<User>().BuildMock();
            _userRepoMock.Setup(r => r.Query()).Returns(emptyUsers);

            var dto = new RegisterDTO { Name = "Ali", Email = "ali@test.com", Password = "123456", Role = "Citizen" };

            var result = await _sut.RegisterAsync(dto);

            result.Should().NotBeNull();
            result.Email.Should().Be("ali@test.com");
            result.Role.Should().Be("Citizen");
            result.Token.Should().NotBeNullOrEmpty();

            _userRepoMock.Verify(r => r.AddAsync(It.IsAny<User>()), Times.Once);
            _vendorRepoMock.Verify(r => r.AddAsync(It.IsAny<Vendor>()), Times.Never);
        }

        [Fact]
        public async Task RegisterAsync_VendorAdminWithOperatingArea_CreatesUserAndVendor()
        {
            var emptyUsers = new List<User>().BuildMock();
            _userRepoMock.Setup(r => r.Query()).Returns(emptyUsers);

            Vendor? capturedVendor = null;
            _vendorRepoMock.Setup(r => r.AddAsync(It.IsAny<Vendor>()))
                .Callback<Vendor>(v => capturedVendor = v)
                .Returns(Task.CompletedTask);

            var dto = new RegisterDTO
            {
                Name = "Green Vendor",
                Email = "vendor@test.com",
                Password = "123456",
                Role = "VendorAdmin",
                OperatingArea = "Nasr City"
            };

            var result = await _sut.RegisterAsync(dto);

            result.Role.Should().Be("VendorAdmin");
            _vendorRepoMock.Verify(r => r.AddAsync(It.IsAny<Vendor>()), Times.Once);

            capturedVendor.Should().NotBeNull();
            capturedVendor!.OperatingArea.Should().Be("Nasr City");
            capturedVendor.Name.Should().Be("Green Vendor");
        }

        [Fact]
        public async Task RegisterAsync_VendorAdminWithoutOperatingArea_ThrowsException()
        {
            var emptyUsers = new List<User>().BuildMock();
            _userRepoMock.Setup(r => r.Query()).Returns(emptyUsers);

            var dto = new RegisterDTO
            {
                Name = "Green Vendor",
                Email = "vendor@test.com",
                Password = "123456",
                Role = "VendorAdmin",
                OperatingArea = null
            };

            Func<Task> act = async () => await _sut.RegisterAsync(dto);

            await act.Should().ThrowAsync<Exception>()
                .WithMessage("OperatingArea is required for VendorAdmin registration");

            _vendorRepoMock.Verify(r => r.AddAsync(It.IsAny<Vendor>()), Times.Never);
        }

        [Fact]
        public async Task RegisterAsync_WithExistingEmail_ThrowsException()
        {
            var existingUsers = new List<User>
            {
                new User { Id = Guid.NewGuid(), Email = "ali@test.com", Role = "Citizen" }
            }.BuildMock();

            _userRepoMock.Setup(r => r.Query()).Returns(existingUsers);

            var dto = new RegisterDTO { Email = "ali@test.com", Password = "123456", Role = "Citizen" };

            Func<Task> act = async () => await _sut.RegisterAsync(dto);

            await act.Should().ThrowAsync<Exception>().WithMessage("Email already exists");

            _userRepoMock.Verify(r => r.AddAsync(It.IsAny<User>()), Times.Never);
        }

        [Fact]
        public async Task RegisterAsync_Always_StoresHashedPasswordNotPlainText()
        {
            var emptyUsers = new List<User>().BuildMock();
            _userRepoMock.Setup(r => r.Query()).Returns(emptyUsers);

            User? capturedUser = null;
            _userRepoMock.Setup(r => r.AddAsync(It.IsAny<User>()))
                .Callback<User>(u => capturedUser = u)
                .Returns(Task.CompletedTask);

            var dto = new RegisterDTO { Name = "Ali", Email = "ali@test.com", Password = "123456", Role = "Citizen" };

            await _sut.RegisterAsync(dto);

            capturedUser.Should().NotBeNull();
            capturedUser!.PasswordHash.Should().NotBeNullOrEmpty();
            capturedUser.PasswordHash.Should().NotBe("123456");
        }

        #endregion

        #region LoginAsync

        [Fact]
        public async Task LoginAsync_WithCorrectCredentials_ReturnsToken()
        {
            var hasher = new PasswordHasher<User>();
            var existingUser = new User { Id = Guid.NewGuid(), Name = "Ali", Email = "ali@test.com", Role = "Citizen" };
            existingUser.PasswordHash = hasher.HashPassword(existingUser, "123456");

            var users = new List<User> { existingUser }.BuildMock();
            _userRepoMock.Setup(r => r.Query()).Returns(users);

            var dto = new LoginDTO { Email = "ali@test.com", Password = "123456" };

            var result = await _sut.LoginAsync(dto);

            result.Should().NotBeNull();
            result.Email.Should().Be("ali@test.com");
            result.Token.Should().NotBeNullOrEmpty();
        }

        [Fact]
        public async Task LoginAsync_WithNonExistentEmail_ThrowsException()
        {
            var emptyUsers = new List<User>().BuildMock();
            _userRepoMock.Setup(r => r.Query()).Returns(emptyUsers);

            var dto = new LoginDTO { Email = "ghost@test.com", Password = "123456" };

            Func<Task> act = async () => await _sut.LoginAsync(dto);

            await act.Should().ThrowAsync<Exception>().WithMessage("Invalid Email or Password");
        }

        [Fact]
        public async Task LoginAsync_WithWrongPassword_ThrowsException()
        {
            var hasher = new PasswordHasher<User>();
            var existingUser = new User { Id = Guid.NewGuid(), Name = "Ali", Email = "ali@test.com", Role = "Citizen" };
            existingUser.PasswordHash = hasher.HashPassword(existingUser, "123456");

            var users = new List<User> { existingUser }.BuildMock();
            _userRepoMock.Setup(r => r.Query()).Returns(users);

            var dto = new LoginDTO { Email = "ali@test.com", Password = "wrong-password" };

            Func<Task> act = async () => await _sut.LoginAsync(dto);

            await act.Should().ThrowAsync<Exception>().WithMessage("Invalid Email or Password");
        }

        #endregion

        #region GenerateJwtToken

        [Fact]
        public async Task LoginAsync_ReturnsToken_WithCorrectClaims()
        {
            var hasher = new PasswordHasher<User>();
            var existingUser = new User { Id = Guid.NewGuid(), Name = "Ali", Email = "ali@test.com", Role = "Citizen" };
            existingUser.PasswordHash = hasher.HashPassword(existingUser, "123456");

            var users = new List<User> { existingUser }.BuildMock();
            _userRepoMock.Setup(r => r.Query()).Returns(users);

            var dto = new LoginDTO { Email = "ali@test.com", Password = "123456" };

            var result = await _sut.LoginAsync(dto);

            var handler = new JwtSecurityTokenHandler();
            var jwt = handler.ReadJwtToken(result.Token);

            jwt.Claims.First(c => c.Type == ClaimTypes.NameIdentifier).Value
                .Should().Be(existingUser.Id.ToString());

            jwt.Claims.First(c => c.Type == ClaimTypes.Name).Value
                .Should().Be("Ali");

            jwt.Claims.First(c => c.Type == ClaimTypes.Email).Value
                .Should().Be("ali@test.com");

            jwt.Claims.First(c => c.Type == ClaimTypes.Role).Value
                .Should().Be("Citizen");
        }

        #endregion
    }
}
