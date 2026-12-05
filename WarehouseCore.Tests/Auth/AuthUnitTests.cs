using System.Text;
using Application.Auth;
using Application.Auth.Requests;
using Application.Auth.Responses;
using Application.Auth.TokenService;
using Application.Companies;
using Application.CompanyContext;
using Application.Features;
using Domain.Models;
using Infrastructure;
using Infrastructure.ResponsePatterns;
using Microsoft.AspNetCore.Http;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Moq;
using Xunit;

namespace WarehouseCore.Tests.Auth
{
    public class AuthUnitTests : MyIAsyncLifetime
    {
        private Mock<UserLoginCreator> _loginCreatorMock = null!;
        private Mock<ITokenService> _tokenServiceMock = null!;
        private Mock<IHttpContextAccessor> _httpContextAccessorMock = null!;
        private AuthService _authService = null!;
        private DbContextOptions<WmsDbContext> _wmsOptions = null!;

        public override async ValueTask InitializeAsync()
        {
            // Registry database
            _registryConnection = new SqliteConnection("Data Source=:memory:");
            await _registryConnection.OpenAsync();

            var registryOptions = new DbContextOptionsBuilder<RegistryDbContext>()
                .UseSqlite(_registryConnection)
                .Options;

            _registryDbContext = new RegistryDbContext(registryOptions);
            await _registryDbContext.Database.EnsureCreatedAsync();

            // WMS database. All contexts created by CreateWmsContext share this connection.
            _wmsConnection = new SqliteConnection("Data Source=:memory:");
            await _wmsConnection.OpenAsync();

            _wmsOptions = new DbContextOptionsBuilder<WmsDbContext>()
                .UseSqlite(_wmsConnection)
                .Options;

            _wmsDbContext = new WmsDbContext(_wmsOptions);
            await _wmsDbContext.Database.EnsureCreatedAsync();

            _userId = Ulid.NewUlid();
            _companyContextMock = new Mock<ICurrentCompanyContext>();
            _factoryMock = new Mock<IWmsDbContextFactory>();
            _validatorMock = new Mock<ICompanyAcessValidator>();

            _validatorMock
                .Setup(x => x.EnsureUserExistsAsync(
                    It.IsAny<WmsDbContext>(),
                    _userId,
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(true);

            _loginCreatorMock = new Mock<UserLoginCreator>();
            _tokenServiceMock = new Mock<ITokenService>();
            _httpContextAccessorMock = new Mock<IHttpContextAccessor>();

            // Return a fresh DbContext on every service call.
            // The contexts share the same open SQLite connection/database.
            _factoryMock
                .Setup(x => x.GetContextAsync(
                    It.IsAny<Ulid>(),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(() => CreateWmsContext());

            _authService = new AuthService(
                _factoryMock.Object,
                _tokenServiceMock.Object,
                _registryDbContext,
                _loginCreatorMock.Object,
                _httpContextAccessorMock.Object,
                _companyContextMock.Object);

            await Task.CompletedTask;
        }

        public override async ValueTask DisposeAsync()
        {
            await _registryDbContext.DisposeAsync();
            await _registryConnection.DisposeAsync();
            await _wmsDbContext.DisposeAsync();
            await _wmsConnection.DisposeAsync();
            await Task.CompletedTask;
        }

        private WmsDbContext CreateWmsContext()
            => new WmsDbContext(_wmsOptions);

        private void SetupGeneratedLogin(string login)
        {
            _loginCreatorMock
                .Setup(x => x.CreateLogin(
                    It.IsAny<Ulid>(),
                    It.IsAny<string>(),
                    It.IsAny<string>()))
                .Returns(login);
        }

        private void SetupAccessToken(User user, Ulid companyId, string accessToken = "access-token")
        {
            _tokenServiceMock
                .Setup(x => x.AppendCookiesAndGetAccessToken(
                    It.Is<User>(u => u.Id == user.Id),
                    companyId))
                .Returns(accessToken);
        }

        private void SetupHttpContextWithRefreshToken(string? refreshToken)
        {
            var httpContext = new DefaultHttpContext();

            if (refreshToken is not null)
                httpContext.Request.Headers.Cookie = $"refreshToken={refreshToken}";

            _httpContextAccessorMock
                .SetupGet(x => x.HttpContext)
                .Returns(httpContext);
        }

        private async Task<User> GetUserByLogin(string login)
        {
            await using var context = CreateWmsContext();

            return await context.Users.SingleAsync(x => x.Login == login);
        }
  
        // RegistrateUserAsync

        [Fact]
        public async Task RegistrateUserAsync_ReturnSuccessDTO()
        {
            var company = await AddCompany();
            await AddUser(Ulid.NewUlid(), company.Id, "firstAdmin", Domain.Models.UserType.Admin);

            SetNewCompanySettings(company.Id);

            SetupGeneratedLogin("WH-MK-1234");

            var request = new RegistrateUserRequest(
                "Maxim",
                "Kvyatkovsky",
                "NewPassword123",
                UserType.Worker);

            var result = await _authService.RegistrateUserAsync(
                request,
                CancellationToken.None,
                company.Id);

            Assert.True(result.IsSuccess);
            Assert.NotNull(result.Data);
            Assert.Null(result.ErrorMessage);
            Assert.Null(result.ErrorType);
            Assert.IsAssignableFrom<RegistrateUserResponse>(result.Data);

            var savedUser = await GetUserByLogin("WH-MK-1234");
            Assert.Equal("Maxim", savedUser.FirstName);
            Assert.Equal("Kvyatkovsky", savedUser.SecondName);
            Assert.Equal(UserType.Worker, savedUser.Type);
            Assert.True(BCrypt.Net.BCrypt.EnhancedVerify(
                "NewPassword123",
                savedUser.PasswordHash));
        }

        [Fact]
        public async Task RegistrateUserAsync_IncorrectLogin_ReturnValidation()
        {
            var company = await AddCompany();
            await AddUser(Ulid.NewUlid(), company.Id, "firstAdmin", Domain.Models.UserType.Admin);

            SetNewCompanySettings(company.Id);
            SetupGeneratedLogin(string.Empty);

            var request = new RegistrateUserRequest(
                null,
                null,
                "NewPassword123",
                UserType.Worker);

            var result = await _authService.RegistrateUserAsync(
                request,
                CancellationToken.None,
                company.Id);

            Assert.False(result.IsSuccess);
            Assert.Null(result.Data);
            Assert.NotNull(result.ErrorType);
            Assert.NotNull(result.ErrorMessage);
            Assert.Equal(ErrorType.Validation, result.ErrorType);
        }

        [Fact]
        public async Task RegistrateUserAsync_LoginAlreadyExists_ReturnConflict()
        {
            var company = await AddCompany();
            await AddUser(Ulid.NewUlid(), company.Id, "firstAdmin", Domain.Models.UserType.Admin);
            var user = await AddUser(Ulid.NewUlid(), company.Id, "Maxim", UserType.Worker);

            user.SecondName = "Kvyatkovsky";
            user.Login = "login123";
            await _wmsDbContext.SaveChangesAsync();

            SetNewCompanySettings(company.Id);
            SetupGeneratedLogin("login123");

            var request = new RegistrateUserRequest(
                "Maxim",
                "Kvyatkovsky",
                "NewPassword123",
                UserType.Worker);

            var result = await _authService.RegistrateUserAsync(
                request,
                CancellationToken.None,
                company.Id);

            Assert.False(result.IsSuccess);
            Assert.Null(result.Data);
            Assert.NotNull(result.ErrorType);
            Assert.NotNull(result.ErrorMessage);
            Assert.Equal(ErrorType.Conflict, result.ErrorType);
        }

        // LogInUserAsync

        [Fact]
        public async Task LogInUserAsync_ReturnSuccessDTO()
        {
            var company = await AddCompany();
            var passwordHash = BCrypt.Net.BCrypt.EnhancedHashPassword("Password123", workFactor: 11);

            var user = new User(
                Ulid.NewUlid(),
                "Maxim",
                "Kvyatkovsky",
                "WH-MK-1234",
                passwordHash,
                company.Id);

            _wmsDbContext.Users.Add(user);
            await _wmsDbContext.SaveChangesAsync(CancellationToken.None);

            SetupAccessToken(user, company.Id, "access-token");

            var request = new LogInUserRequest(
                company.Code,
                user.Login,
                "Password123");

            var result = await _authService.LogInUserAsync(
                request,
                CancellationToken.None);

            Assert.True(result.IsSuccess);
            Assert.NotNull(result.Data);
            Assert.Equal(user.Id, result.Data.userId);
            Assert.Equal(user.Login, result.Data.Login);
            Assert.Equal("access-token", result.Data.AccessToken);

            _tokenServiceMock.Verify(
                x => x.AppendCookiesAndGetAccessToken(
                    It.Is<User>(u => u.Id == user.Id),
                    company.Id),
                Times.Once);
        }

        [Fact]
        public async Task LogInUserAsync_CompanyNotFound_ReturnNotFound()
        {
            var request = new LogInUserRequest(
                "UNKNOWN",
                "some-login",
                "Password123");

            var result = await _authService.LogInUserAsync(
                request,
                CancellationToken.None);

            Assert.False(result.IsSuccess);
            Assert.Null(result.Data);
            Assert.Equal(ErrorType.NotFound, result.ErrorType);
            Assert.Equal("Company not found", result.ErrorMessage);
        }

        [Fact]
        public async Task LogInUserAsync_InactiveCompany_ReturnNotFound()
        {
            var company = await AddCompany();
            company.IsActive = false;
            await _registryDbContext.SaveChangesAsync();

            var request = new LogInUserRequest(
                company.Code,
                "some-login",
                "Password123");

            var result = await _authService.LogInUserAsync(
                request,
                CancellationToken.None);

            Assert.False(result.IsSuccess);
            Assert.Equal(ErrorType.NotFound, result.ErrorType);
            Assert.Equal("Company not found", result.ErrorMessage);
            _factoryMock.Verify(
                x => x.GetContextAsync(It.IsAny<Ulid>(), It.IsAny<CancellationToken>()),
                Times.Never);
        }

        [Fact]
        public async Task LogInUserAsync_UserNotFound_ReturnUnauthorized()
        {
            var company = await AddCompany();

            var request = new LogInUserRequest(
                company.Code,
                "missing-user",
                "Password123");

            var result = await _authService.LogInUserAsync(
                request,
                CancellationToken.None);

            Assert.False(result.IsSuccess);
            Assert.Null(result.Data);
            Assert.Equal(ErrorType.Unauthorized, result.ErrorType);
            Assert.Equal("Invalid credentials", result.ErrorMessage);
        }

        [Fact]
        public async Task LogInUserAsync_IncorrectPassword_ReturnUnauthorized()
        {
            var company = await AddCompany();
            var passwordHash = BCrypt.Net.BCrypt.EnhancedHashPassword("CorrectPassword", workFactor: 4);

            var user = new User(
                Ulid.NewUlid(),
                "Maxim",
                "Kvyatkovsky",
                "WH-MK-1234",
                passwordHash,
                company.Id);

            _wmsDbContext.Users.Add(user);
            await _wmsDbContext.SaveChangesAsync();

            var request = new LogInUserRequest(
                company.Code,
                user.Login,
                "WrongPassword");

            var result = await _authService.LogInUserAsync(
                request,
                CancellationToken.None);

            Assert.False(result.IsSuccess);
            Assert.Null(result.Data);
            Assert.Equal(ErrorType.Unauthorized, result.ErrorType);
            Assert.Equal("Invalid credentials", result.ErrorMessage);

            _tokenServiceMock.Verify(
                x => x.AppendCookiesAndGetAccessToken(It.IsAny<User>(), It.IsAny<Ulid>()),
                Times.Never);
        }

        // RefreshAsync

        [Fact]
        public async Task RefreshAsync_MissingRefreshToken_ReturnUnauthorized()
        {
            SetupHttpContextWithRefreshToken(null);

            var result = await _authService.RefreshAsync(
                Ulid.NewUlid(),
                "COMPANY",
                CancellationToken.None);

            Assert.False(result.IsSuccess);
            Assert.Null(result.Data);
            Assert.Equal(ErrorType.Unauthorized, result.ErrorType);
            Assert.Equal("Refresh token is missing", result.ErrorMessage);
        }

        [Fact]
        public async Task RefreshAsync_CompanyNotFound_ReturnUnauthorized()
        {
            SetupHttpContextWithRefreshToken("refresh-token");

            var result = await _authService.RefreshAsync(
                Ulid.NewUlid(),
                "UNKNOWN",
                CancellationToken.None);

            Assert.False(result.IsSuccess);
            Assert.Equal(ErrorType.Unauthorized, result.ErrorType);
            Assert.Equal("Invalid session", result.ErrorMessage);
        }

        [Fact]
        public async Task RefreshAsync_InactiveCompany_ReturnUnauthorized()
        {
            var company = await AddCompany();
            company.IsActive = false;
            await _registryDbContext.SaveChangesAsync();

            SetupHttpContextWithRefreshToken("refresh-token");

            var result = await _authService.RefreshAsync(
                Ulid.NewUlid(),
                company.Code,
                CancellationToken.None);

            Assert.False(result.IsSuccess);
            Assert.Equal(ErrorType.Unauthorized, result.ErrorType);
            Assert.Equal("Invalid session", result.ErrorMessage);
        }

        [Fact]
        public async Task RefreshAsync_UserNotFound_ReturnUnauthorized()
        {
            var company = await AddCompany();
            SetupHttpContextWithRefreshToken("refresh-token");

            var result = await _authService.RefreshAsync(
                Ulid.NewUlid(),
                company.Code,
                CancellationToken.None);

            Assert.False(result.IsSuccess);
            Assert.Equal(ErrorType.Unauthorized, result.ErrorType);
            Assert.Equal("Invalid session", result.ErrorMessage);
        }

        [Fact]
        public async Task RefreshAsync_ExpiredToken_ReturnUnauthorized()
        {
            var company = await AddCompany();
            var user = await AddUser(Ulid.NewUlid(), company.Id, "Maxim", UserType.Worker);

            user.RefreshTokenExpiersAt = DateTime.UtcNow.AddMinutes(-1);
            user.RefreshTokenHash = BCrypt.Net.BCrypt.HashPassword("refresh-token", workFactor: 4);
            await _wmsDbContext.SaveChangesAsync();

            SetupHttpContextWithRefreshToken("refresh-token");

            var result = await _authService.RefreshAsync(
                user.Id,
                company.Code,
                CancellationToken.None);

            Assert.False(result.IsSuccess);
            Assert.Equal(ErrorType.Unauthorized, result.ErrorType);
            Assert.Equal("Session expired", result.ErrorMessage);
        }

        [Fact]
        public async Task RefreshAsync_MissingRefreshTokenHash_ReturnUnauthorized()
        {
            var company = await AddCompany();
            var user = await AddUser(Ulid.NewUlid(), company.Id, "Maxim", UserType.Worker);

            user.RefreshTokenExpiersAt = DateTime.UtcNow.AddHours(1);
            user.RefreshTokenHash = null;
            await _wmsDbContext.SaveChangesAsync();

            SetupHttpContextWithRefreshToken("refresh-token");

            var result = await _authService.RefreshAsync(
                user.Id,
                company.Code,
                CancellationToken.None);

            Assert.False(result.IsSuccess);
            Assert.Equal(ErrorType.Unauthorized, result.ErrorType);
            Assert.Equal("Invalid session", result.ErrorMessage);
        }

        [Fact]
        public async Task RefreshAsync_IncorrectRefreshToken_ReturnUnauthorized()
        {
            var company = await AddCompany();
            var user = await AddUser(Ulid.NewUlid(), company.Id, "Maxim", UserType.Worker);

            user.RefreshTokenExpiersAt = DateTime.UtcNow.AddHours(1);
            user.RefreshTokenHash = BCrypt.Net.BCrypt.HashPassword("correct-token", workFactor: 4);
            await _wmsDbContext.SaveChangesAsync();

            SetupHttpContextWithRefreshToken("wrong-token");

            var result = await _authService.RefreshAsync(
                user.Id,
                company.Code,
                CancellationToken.None);

            Assert.False(result.IsSuccess);
            Assert.Equal(ErrorType.Unauthorized, result.ErrorType);
            Assert.Equal("Invalid session", result.ErrorMessage);

            _tokenServiceMock.Verify(
                x => x.AppendCookiesAndGetAccessToken(It.IsAny<User>(), It.IsAny<Ulid>()),
                Times.Never);
        }

        [Fact]
        public async Task RefreshAsync_ReturnSuccessDTO()
        {
            var company = await AddCompany();
            var user = await AddUser(Ulid.NewUlid(), company.Id, "Maxim", UserType.Worker);

            user.RefreshTokenExpiersAt = DateTime.UtcNow.AddHours(1);
            user.RefreshTokenHash = BCrypt.Net.BCrypt.HashPassword("refresh-token", workFactor: 4);
            await _wmsDbContext.SaveChangesAsync();

            SetupHttpContextWithRefreshToken("refresh-token");
            SetupAccessToken(user, company.Id, "new-access-token");

            var result = await _authService.RefreshAsync(
                user.Id,
                company.Code,
                CancellationToken.None);

            Assert.True(result.IsSuccess);
            Assert.NotNull(result.Data);
            Assert.Equal(user.Id, result.Data.userId);
            Assert.Equal(user.Login, result.Data.Login);
            Assert.Equal("new-access-token", result.Data.AccessToken);

            _tokenServiceMock.Verify(
                x => x.AppendCookiesAndGetAccessToken(It.IsAny<User>(), company.Id),
                Times.Once);
        }
    }
}
