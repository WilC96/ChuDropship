using Blazored.SessionStorage;
using Microsoft.AspNetCore.Authentication.Negotiate;
using Microsoft.AspNetCore.Authorization;
using MudBlazor.Services;
using ChuDropship.GoodsIn.BL;
using ChuDropship.Infra.Authentication;
using ChuDropship.OpeningTimes.BL.Services.Clients.GoogleBusiness;
using ChuDropship.OpeningTimes.BL.Services.Clients.Requestors;
using Serilog;
using Shared.MailService;
using Shared.StateContainers.GoodsIn;
using Shared.StateContainers.OpeningTimes.StateServices;
using Shared.StateContainers.OpeningTimes;
using Tewr.Blazor.FileReader;
using ChuDropship.UX;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using HealthChecks.UI.Client;
using ChuDropship.Infra.Health;
using ChuDropship.BigCommerceClient;
using Serilog.Events;
using Shared.Model.SSMS;
using ChuDropship.SqlDataAccess;
using ChuDropship.Client.BigCommerce;
using ChuDropship.Client.BigCommerce.StockEnquiry;
using Shared.StateContainers.Documentation;
using ChuDropship.StockEnquiry.BL;
using ChuDropship.CustomerHistory.BL;
using ChuDropship.Direct.BL;
using Shared.StateContainers.UserInfo;
using Shared.StateContainers.StockEnquiry;
using ChuDropship.ISM.BL.Services;
using ChuDropship.SqlDataAccess.Ism;
using ChuDropship.SqlDataAccess.GoodsIn;
using ChuDropship.Extensions.Services;
using ChuDropship.SqlDataAccess.IntranetServer;
using ChuDropship.SqlDataAccess.StockAdjustments;
using Append.Blazor.Printing;
using ChuDropship.SqlDataAccess.MSBC;
using Shared.Model.Core;
using ChuDropship.Client.Api.CygnusApi;
using ChuDropship.SqlDataAccess.Ordering.Itinerary;

Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .CreateBootstrapLogger();

Log.Information("Starting up");

try
{
    var builder = WebApplication.CreateBuilder(args);

    builder.Host.UseSerilog((context, services, configuration) =>
    {
        configuration
        .MinimumLevel.Verbose()
        .MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
        .ReadFrom.Configuration(context.Configuration)
        .ReadFrom.Services(services)
        .Enrich.FromLogContext()
        .WriteTo.Console();
    });

    builder.Configuration.SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
            .AddJsonFile($"appsettings.{Environment.MachineName}.json", optional: true, reloadOnChange: true)
            .Build();

    builder.Services.AddAuthentication(NegotiateDefaults.AuthenticationScheme)
        .AddNegotiate();

    builder.Services.AddHealthChecks()
        .AddCheck<BigCommerceHealthCheck>("BigCommerce")
        .AddCheck<InterlinkHealthCheck>("Interlink");

    // Bind configurations
    builder.Services.Configure<StoreConfiguration>(builder.Configuration.GetSection("BigCommerce").GetSection("Stores:0"));
    builder.Services.Configure<GoogleApiConfiguration>(builder.Configuration.GetSection("GoogleApi"));
    builder.Services.Configure<RetailBlConfiguration>(builder.Configuration.GetSection("RetailBlConfiguration"));
    builder.Services.Configure<InternalApiConfiguration>(builder.Configuration.GetSection(nameof(InternalApiConfiguration)));
    builder.Services.Configure<EmailerConfig>(builder.Configuration.GetSection("EmailerConfig"));
    builder.Services.Configure<DeliveryCheckerConfig>(builder.Configuration.GetSection("DeliveryCheckerConfig"));

    builder.Services.AddSingleton<IAuthorizationHandler, IsSystemsUserHandler>();
    builder.Services.AddSingleton<IAuthorizationHandler, IsMarketplaceExecUserHandler>();

    builder.Services.RegisterChuDropshipUxServices();
    builder.Services.RegisterChuDropshipGoodsInDependencies();

    builder.Services.AddAuthorization(options =>
    {
        // By default, all incoming requests will be authorized according to the default policy.
        options.FallbackPolicy = options.DefaultPolicy;

        options.AddPolicy("IsSystemsUser", policy => policy.Requirements.Add(new IsSystemsUser()));
        options.AddPolicy("IsMarketplaceExecUser", policy => policy.Requirements.Add(new IsMarketplaceExecUser()));
    });

    builder.Services.AddServerSideBlazor().AddHubOptions(o =>
    {
        o.MaximumReceiveMessageSize = 102400000;
    });

    // Add middleware
    _ = builder.Services.AddRazorPages();
    builder.Services.AddServerSideBlazor();
    builder.Services.AddMudServices();

    builder.Services.AddHttpContextAccessor();

    builder.Services.AddFileReaderService();

    builder.Services.AddBlazoredSessionStorage();

    // Add services to the container.
    //builder.Services.AddTransient<IBigCommerceClient, BigCommerceClient>(); //reuse if facing issues with new services

    builder.RegisterBigCommerceHttpClient();
    builder.RegisterGraphQlLiveHttpClient();
    builder.RegisterInterlinkHttpClient();
    builder.RegisterChuDropshipCygnusApiClient();

    // Sql DB services
    builder.Services.AddTransient<IIntranetSqlDataAccessClient, IntranetSqlDataAccessClient>();
    builder.Services.AddTransient<IWebdbclusterSqlDataAccessClient, WebdbclusterSqlDataAccessClient>();
    builder.Services.AddTransient<IAzureSqlDataAccessClient, AzureSqlDataAccessClient>();

    builder.Services.AddTransient<IBranchTableIntranet, BranchTableIntranet>();

    builder.Services.AddTransient<StockEnquiryProductComparer>();
    builder.Services.AddTransient<IOldStockEnquiryService, OldStockEnquiryService>();

    builder.Services.AddTransient<IGenericSqlQueryClient, GenericSqlQueryClient>();

    builder.Services.AddTransient<IIsmAzureSql, IsmAzureSql>();
    builder.Services.AddTransient<IReadOnlyIsmAzureRepo, IsmAzureRepo>();
    builder.Services.AddTransient<IWriteOnlyIsmAzureRepo, IsmAzureRepo>();
    builder.Services.AddTransient<IMsbcViewService, MsbcViewService>();

    builder.Services.AddTransient<IGoodsInIntranetSql, GoodsInIntranetSql>();

    builder.Services.AddTransient<IReadOnlyStockAdjustmentsRepo, StockAdjustmentsAzureSql>();
    builder.Services.AddTransient<IWriteOnlyStockAdjustmentsRepo, StockAdjustmentsAzureSql>();

    builder.Services.AddTransient<IStockAdjustmentQueries, StockAdjustmentQueries>();
    builder.Services.AddTransient<ICarrierBagsQueries, CarrierBagsQueries>();

    builder.Services.AddTransient<IReadOnlyMsbcFactSalesService, MsbcFactSalesService>();

    // Services
    builder.Services.AddSingleton<IEmailService, EmailService>();

    builder.Services.AddTransient<ILocationClient, LocationClient>();
    builder.Services.AddTransient<IInventoryClient, InventoryClient>();
    builder.Services.AddTransient<IGoogleApiClient, GoogleApiClient>();

    builder.Services.AddTransient<ICustomerDetailsService, CustomerDetailsService>();

    builder.Services.AddTransient<IIsmFactoryService, IsmFactoryService>();

    builder.Services.AddTransient<IDirectTransactionBuilderService, DirectTransactionBuilderService>();

    builder.Services.AddSingleton<ProductTableMediatorService>();

    builder.Services.AddTransient<IReadOnlyCygnusItemService, CygnusItemService>();
    builder.Services.AddTransient<IWriteOnlyCygnusItemService, CygnusItemService>();

    builder.Services.AddScoped<IPrintingService, PrintingService>();

    //builder.Services.AddScoped<CircuitHandler, CircuitEvents>();

    // Add states
    builder.Services.AddScoped<IGraphQlBearerTokenService, GraphQlBearerTokenService>();
    builder.Services.AddScoped<UserInfoStateService>();

    builder.Services.AddScoped<RetailDeliveryLoginState>();
    builder.Services.AddScoped<GoodsInSnackbarInvoke>();

    builder.Services.AddScoped<DocumentationState>();
    builder.Services.AddScoped<IDocumentationService, DocumentationService>();

    builder.Services.AddScoped<QuotaState>();
    builder.Services.AddScoped<IQuotaService, QuotaService>();

    builder.Services.AddScoped<IMailService, MailService>();

    builder.Services.AddScoped<BrowserDimensionState>(); // For testing
    builder.Services.AddScoped<IBrowserService, BrowserService>(); // For testing

    var app = builder.Build();

    // Configure the HTTP request pipeline.
    if (!app.Environment.IsDevelopment())
    {
        app.UseExceptionHandler("/Error");
        // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
        app.UseHsts();
    }

    //app.UseHttpsRedirection(); // Do not use ssl for now

    app.UseStaticFiles();

    app.MapHealthChecks("/_healthz", new HealthCheckOptions
    {
        ResponseWriter = UIResponseWriter.WriteHealthCheckUIResponse
    });

    // user will need to log in without this
    app.UseAuthentication();

    app.UseAuthorization();

    app.UseRouting();
    app.MapBlazorHub(options => options.WebSockets.CloseTimeout = new TimeSpan(1, 1, 1));
    app.MapFallbackToPage("/_Host");

    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "Host terminated unexpectedly");
}
finally
{
    Log.CloseAndFlush();
}