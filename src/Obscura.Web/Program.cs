using Microsoft.EntityFrameworkCore;
using Obscura.Web;
using Obscura.Web.Controllers;
using Obscura.Web.Data;
using Obscura.Web.Development;
using Obscura.Web.Services;
using Obscura.Web.Services.Cases;

var setupIdentity = args is ["--setup-identity"] or ["--reset-admin-password"];
var testCases = args is ["--prepare-stage07-tests"] or ["--remove-stage07-tests"]
    or ["--prepare-stage08-tests"] or ["--remove-stage08-tests"]
    or ["--prepare-stage09-tests"] or ["--remove-stage09-tests"]
    or ["--prepare-stage10-tests"] or ["--remove-stage10-tests"];
var casePacks = args.Length > 0 && args[0] is "--seed-official-cases" or "--validate-case-packs" or "--refresh-official-case-presentation";
var builder = WebApplication.CreateBuilder(setupIdentity || testCases || casePacks ? [] : args);

if (testCases || casePacks)
{
    builder.Logging.AddFilter("Microsoft.EntityFrameworkCore.Database.Command", LogLevel.Warning);
}

builder.Services.AddControllersWithViews(options =>
    {
        if (!builder.Environment.IsDevelopment())
        {
            options.Conventions.Add(new HideDesignShowcaseConvention());
        }
    })
    .AddDataAnnotationsLocalization(options =>
        options.DataAnnotationLocalizerProvider = (_, factory) => factory.Create(typeof(SharedResource)));
builder.Services.AddLocalization(options => options.ResourcesPath = "Resources");
builder.Services.Configure<RequestLocalizationOptions>(options =>
{
    options.SetDefaultCulture("en")
        .AddSupportedCultures("en", "ar")
        .AddSupportedUICultures("en", "ar");
    options.ApplyCurrentCultureToResponseHeaders = true;
});

builder.Services.AddDbContext<ApplicationDbContext>((services, options) =>
{
    var configuration = services.GetRequiredService<IConfiguration>();
    options.UseNpgsql(configuration.GetConnectionString("Obscura"));
});
builder.Services.AddDataProtection();
builder.Services.AddObscuraAccounts();
builder.Services.AddSingleton<CaseMediaStorage>();
builder.Services.AddSingleton<SolutionAccessTicketService>();
builder.Services.AddScoped<CaseContentWriter>();
builder.Services.AddScoped<CasePublicationValidator>();
builder.Services.AddScoped<PublishedCaseCatalog>();
builder.Services.AddScoped<InvestigatorCaseReader>();
builder.Services.AddScoped<InvestigationEngineReader>();
builder.Services.AddScoped<AdvancedInvestigationReader>();
builder.Services.AddScoped<CaseResultsService>();
builder.Services.AddHealthChecks()
    .AddCheck<PostgreSqlHealthCheck>("postgresql");

var app = builder.Build();

if (casePacks)
{
    Environment.ExitCode = await OfficialCaseSetup.RunAsync(app, args);
    return;
}

if (testCases)
{
    var stage = args[0].EndsWith("stage10-tests", StringComparison.Ordinal) ? "10"
        : args[0].EndsWith("stage09-tests", StringComparison.Ordinal) ? "09"
        : args[0].EndsWith("stage08-tests", StringComparison.Ordinal) ? "08"
        : "07";
    Environment.ExitCode = await Stage07TestCases.RunAsync(app,
        remove: args[0].StartsWith("--remove-", StringComparison.Ordinal),
        stage: stage);
    return;
}

if (setupIdentity)
{
    await using var scope = app.Services.CreateAsyncScope();
    try
    {
        var resetPassword = args[0] == "--reset-admin-password";
        await scope.ServiceProvider.GetRequiredService<IdentitySetup>().ApplyAsync(
            app.Configuration["IdentitySetup:AdminEmail"], app.Configuration["IdentitySetup:AdminPassword"], resetPassword);
        Console.WriteLine(resetPassword ? "Admin password reset." : "OBSCURA Identity setup complete.");
    }
    catch (IdentitySetupException exception)
    {
        Console.Error.WriteLine(exception.Message);
        Environment.ExitCode = 1;
    }
    catch (Exception)
    {
        Console.Error.WriteLine("Identity setup could not access the migrated PostgreSQL database.");
        Environment.ExitCode = 1;
    }
    return;
}

app.UseRequestLocalization();
app.UseStaticFiles();
app.UseRouting();
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();

if (app.Environment.IsDevelopment())
{
    app.MapHealthChecks("/health");
}

app.MapDefaultControllerRoute();
app.Run();

// Expose the startup entry point to the integration test host.
public partial class Program { }
