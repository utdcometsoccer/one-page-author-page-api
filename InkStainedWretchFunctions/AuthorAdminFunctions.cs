using System.Security.Claims;
using System.Text.Json;
using InkStainedWretch.OnePageAuthorAPI.API;
using InkStainedWretch.OnePageAuthorAPI.Authentication;
using InkStainedWretch.OnePageAuthorAPI.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace InkStainedWretchFunctions;

public sealed class AuthorAdminFunctions
{
    private readonly ILogger<AuthorAdminFunctions> _logger;
    private readonly IAuthorDataService _authorDataService;
    private readonly IJwtValidationService _jwtValidationService;
    private readonly IScopeValidationService _scopeValidationService;
    private readonly IConfiguration _configuration;
    private readonly IHostEnvironment _environment;

    public AuthorAdminFunctions(
        ILogger<AuthorAdminFunctions> logger,
        IAuthorDataService authorDataService,
        IJwtValidationService jwtValidationService,
        IScopeValidationService scopeValidationService,
        IConfiguration configuration,
        IHostEnvironment environment)
    {
        _logger = logger;
        _authorDataService = authorDataService;
        _jwtValidationService = jwtValidationService;
        _scopeValidationService = scopeValidationService;
        _configuration = configuration;
        _environment = environment;
    }

    [Function("AdminAuthors")]
    public async Task<IActionResult> List(
        [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "management/authors")] HttpRequest req)
    {
        var authError = await AuthorizeAsync(req, "Author.Read");
        if (authError != null)
            return authError;

        var page = 1;
        if (req.Query.TryGetValue("page", out var pageValue)
            && int.TryParse(pageValue, out var requestedPage)
            && requestedPage > 0)
        {
            page = requestedPage;
        }

        var authors = await _authorDataService.GetAllAuthorsPagedAsync(page);
        return new OkObjectResult(authors);
    }

    [Function("AdminAuthor")]
    public async Task<IActionResult> Run(
        [HttpTrigger(AuthorizationLevel.Anonymous, "get", "put", Route = "management/authors/{authorId}")] HttpRequest req,
        string authorId)
    {
        if (!Guid.TryParse(authorId, out var parsedAuthorId))
            return new BadRequestObjectResult(new { error = "Author ID must be a GUID." });

        var requiredScope = HttpMethods.IsPut(req.Method) ? "Author.Write" : "Author.Read";
        var authError = await AuthorizeAsync(req, requiredScope);
        if (authError != null)
            return authError;

        if (HttpMethods.IsGet(req.Method))
        {
            var authorData = await _authorDataService.GetAdminAuthorAsync(parsedAuthorId);
            return authorData == null
                ? new NotFoundObjectResult(new { error = "Author not found." })
                : new OkObjectResult(authorData);
        }

        if (!HttpMethods.IsPut(req.Method))
            return new StatusCodeResult(StatusCodes.Status405MethodNotAllowed);

        AuthorAdminData? data;
        try
        {
            data = await req.ReadFromJsonAsync<AuthorAdminData>();
        }
        catch (JsonException)
        {
            return new BadRequestObjectResult(new { error = "Request body must contain valid author JSON." });
        }

        if (data == null)
            return new BadRequestObjectResult(new { error = "Request body is required." });

        try
        {
            var saved = await _authorDataService.SaveAdminAuthorAsync(parsedAuthorId, data);
            return saved == null
                ? new NotFoundObjectResult(new { error = "Author not found." })
                : new OkObjectResult(saved);
        }
        catch (ArgumentException ex)
        {
            return new BadRequestObjectResult(new { error = ex.Message });
        }
    }

    private async Task<IActionResult?> AuthorizeAsync(HttpRequest req, string requiredScope)
    {
        if (_environment.IsDevelopment() && _configuration.GetValue<bool>("ADMIN_AUTH_DISABLED"))
            return null;

        var (user, errorResult) = await JwtAuthenticationHelper.ValidateJwtTokenAsync(
            req,
            _jwtValidationService,
            _logger);
        if (errorResult != null)
            return errorResult;

        if (user == null || !_scopeValidationService.HasRequiredScope(user, requiredScope))
            return new ObjectResult(new { error = $"The {requiredScope} scope is required." })
            {
                StatusCode = StatusCodes.Status403Forbidden
            };

        return null;
    }
}
