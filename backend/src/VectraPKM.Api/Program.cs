using Microsoft.AspNetCore.Mvc;
using Microsoft.OpenApi;
using Serilog;
using System.Text.Json.Serialization;
using VectraPKM.Api.Controllers;
using VectraPKM.Api.Logging;
using VectraPKM.Auth.Api;
using VectraPKM.Workspaces.Api;
using VectraPKM.Shared.Api.Contracts;

Log.Logger = LoggingExtensions.CreateBootstrapLogger("VectraPKM.Api");

try
{
    var builder = WebApplication.CreateBuilder(args);
    builder.AddVectraLogging("VectraPKM.Api");
    builder.Services.AddAuthModule(builder.Configuration);
    builder.Services.AddWorkspacesModule(builder.Configuration);
    builder.Services.AddControllers().AddJsonOptions(options =>
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
    builder.Services.Configure<ApiBehaviorOptions>(options =>
    {
        options.SuppressMapClientErrors = true;
        options.InvalidModelStateResponseFactory = context =>
        {
            var messages = context.ModelState.Values
                .SelectMany(value => value.Errors)
                .Select(error => string.IsNullOrWhiteSpace(error.ErrorMessage)
                    ? "Некорректное тело запроса."
                    : error.ErrorMessage)
                .Distinct();

            return new BadRequestObjectResult(
                new ApiResult<object>(error: string.Join(" ", messages)));
        };
    });
    builder.Services.AddSwaggerGen(options =>
    {
        options.SupportNonNullableReferenceTypes();
        options.NonNullableReferenceTypesAsRequired();
        options.IncludeXmlComments(typeof(AuthModule).Assembly);
        options.IncludeXmlComments(typeof(WorkspacesModule).Assembly);
        options.IncludeXmlComments(typeof(SystemController).Assembly);

        options.SwaggerDoc("v1", new OpenApiInfo
        {
            Title = "VectraPKM API",
            Version = "v1"
        });
    });

    var app = builder.Build();
    app.UseSerilogRequestLogging();
    // Неожиданные исключения логируются middleware, но их подробности не попадают в HTTP-ответ.
    app.UseExceptionHandler(errorApp => errorApp.Run(async context =>
    {
        context.Response.StatusCode = StatusCodes.Status500InternalServerError;
        context.Response.Headers.CacheControl = "no-store";
        await context.Response.WriteAsJsonAsync(
            new ApiResult<object>(error: "Произошла непредвиденная ошибка."),
            context.RequestAborted);
    }));

    if (app.Environment.IsDevelopment())
    {
        app.UseSwagger();
        app.UseSwaggerUI(options =>
        {
            options.SwaggerEndpoint("v1/swagger.json", "VectraPKM API v1");
            options.DocumentTitle = "VectraPKM API";
        });
    }

    app.UseRouting();
    app.UseRateLimiter();
    app.UseAuthentication();
    app.UseAuthorization();
    app.MapControllers();
    await app.RunAsync();
}
catch (Exception ex)
{
    Log.Fatal(ex, "VectraPKM API terminated unexpectedly");
    Environment.ExitCode = 1;
}
finally
{
    await Log.CloseAndFlushAsync();
}

