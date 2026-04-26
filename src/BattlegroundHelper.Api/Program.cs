using BattlegroundHelper.Api.Services;
using BattlegroundHelper.Core.Advice;
using BattlegroundHelper.Core.Contracts;
using BattlegroundHelper.Core.Meta;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<IMetaProvider>(_ =>
{
    var metaPath = MetaPath.Resolve(builder.Environment.ContentRootPath);
    return StaticMetaProvider.FromFile(metaPath);
});
builder.Services.AddSingleton<IAdviceEngine, RuleBasedAdviceEngine>();

var app = builder.Build();

app.MapGet("/health", () => Results.Ok(new { status = "ok" }));

app.MapGet("/v1/meta/current", (IMetaProvider metaProvider) =>
{
    return Results.Ok(new { patch = metaProvider.Patch });
});

app.MapPost("/v1/advice", (AdviceRequest request, IAdviceEngine engine) =>
{
    var response = engine.GetAdvice(request);
    return Results.Ok(response);
});

app.Run();

public partial class Program
{
}
