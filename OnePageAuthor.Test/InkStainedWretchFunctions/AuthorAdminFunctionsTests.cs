using System.Security.Claims;
using InkStainedWretch.OnePageAuthorAPI.API;
using InkStainedWretch.OnePageAuthorAPI.Authentication;
using InkStainedWretch.OnePageAuthorAPI.Interfaces;
using InkStainedWretchFunctions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Moq;

namespace OnePageAuthor.Test.InkStainedWretchFunctions;

public class AuthorAdminFunctionsTests
{
    [Fact]
    public async Task List_UsesRequestedPageAndReturnsServiceResults()
    {
        var fixture = new Fixture("Development", authDisabled: true);
        var expectedAuthors = new List<AuthorApiResponse>
        {
            new()
            {
                id = Guid.NewGuid().ToString(),
                AuthorName = "Author with book",
                Books =
                [
                    new InkStainedWretch.OnePageAuthorAPI.API.Book
                    {
                        Title = "Expected book",
                        Description = "Book description",
                        Url = "https://example.com/book",
                        Cover = "https://example.com/cover.jpg"
                    }
                ]
            }
        };
        fixture.AuthorData.Setup(service => service.GetAllAuthorsPagedAsync(2, 10))
            .ReturnsAsync(expectedAuthors);

        var request = CreateRequest("GET");
        request.QueryString = new QueryString("?page=2");

        var result = await fixture.Function.List(request);

        var ok = Assert.IsType<OkObjectResult>(result);
        Assert.Same(expectedAuthors, ok.Value);
        fixture.AuthorData.Verify(service => service.GetAllAuthorsPagedAsync(2, 10), Times.Once);
    }

    [Fact]
    public async Task Run_ProductionWithDevelopmentOverrideStillRequiresToken()
    {
        var fixture = new Fixture("Production", authDisabled: true);

        var result = await fixture.Function.Run(CreateRequest("GET"), Guid.NewGuid().ToString());

        Assert.IsType<UnauthorizedObjectResult>(result);
        fixture.JwtValidation.Verify(service => service.ValidateTokenAsync(It.IsAny<string>()), Times.Never);
    }

    [Fact]
    public async Task Run_ValidTokenWithoutWriteScope_ReturnsForbidden()
    {
        var fixture = new Fixture("Production");
        fixture.JwtValidation.Setup(service => service.ValidateTokenAsync("valid-token"))
            .ReturnsAsync(new ClaimsPrincipal(new ClaimsIdentity([new Claim("sub", "admin")])));
        fixture.ScopeValidation.Setup(service =>
                service.HasRequiredScope(It.IsAny<ClaimsPrincipal>(), "Author.Write"))
            .Returns(false);

        var result = await fixture.Function.Run(CreateRequest("PUT", "valid-token"), Guid.NewGuid().ToString());

        var forbidden = Assert.IsType<ObjectResult>(result);
        Assert.Equal(StatusCodes.Status403Forbidden, forbidden.StatusCode);
        fixture.AuthorData.Verify(service => service.SaveAdminAuthorAsync(
            It.IsAny<Guid>(), It.IsAny<AuthorAdminData>()), Times.Never);
    }

    [Fact]
    public async Task Run_DevelopmentOverrideAllowsLocalReadWithoutToken()
    {
        var fixture = new Fixture("Development", authDisabled: true);
        var authorId = Guid.NewGuid();
        var data = new AuthorAdminData
        {
            Author = new InkStainedWretch.OnePageAuthorAPI.Entities.Author
            {
                id = authorId.ToString(),
                AuthorName = "Author",
                EmailAddress = "author@example.com",
                TopLevelDomain = "com",
                SecondLevelDomain = "example",
                LanguageName = "en",
                RegionName = "US",
                WelcomeText = string.Empty,
                AboutText = string.Empty,
                CopyrightText = string.Empty
            }
        };
        fixture.AuthorData.Setup(service => service.GetAdminAuthorAsync(authorId))
            .ReturnsAsync(data);

        var result = await fixture.Function.Run(CreateRequest("GET"), authorId.ToString());

        var ok = Assert.IsType<OkObjectResult>(result);
        Assert.Same(data, ok.Value);
        fixture.JwtValidation.Verify(service => service.ValidateTokenAsync(It.IsAny<string>()), Times.Never);
    }

    private static HttpRequest CreateRequest(string method, string? token = null)
    {
        var context = new DefaultHttpContext();
        context.Request.Method = method;
        if (token != null)
            context.Request.Headers.Authorization = $"Bearer {token}";
        return context.Request;
    }

    private sealed class Fixture
    {
        public Mock<IJwtValidationService> JwtValidation { get; } = new();
        public Mock<IScopeValidationService> ScopeValidation { get; } = new();
        public Mock<IAuthorDataService> AuthorData { get; } = new();
        public AuthorAdminFunctions Function { get; }

        public Fixture(string environment, bool authDisabled = false)
        {
            var configuration = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["ADMIN_AUTH_DISABLED"] = authDisabled.ToString()
                })
                .Build();
            var hostEnvironment = new Mock<IHostEnvironment>();
            hostEnvironment.SetupGet(value => value.EnvironmentName).Returns(environment);

            Function = new AuthorAdminFunctions(
                Mock.Of<ILogger<AuthorAdminFunctions>>(),
                AuthorData.Object,
                JwtValidation.Object,
                ScopeValidation.Object,
                configuration,
                hostEnvironment.Object);
        }
    }
}
