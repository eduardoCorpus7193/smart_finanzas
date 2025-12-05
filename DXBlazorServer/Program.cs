using DXBlazorServer.Components;
using Microsoft.Data.SqlClient;
using System.Data;
using DXBlazorServer.Services;
using DXBlazorServer.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddDevExpressBlazor(options =>
{
    options.SizeMode = DevExpress.Blazor.SizeMode.Medium;
});
builder.Services.AddMvc();
builder.Services.AddScoped<DxThemesService>();

// Register a connection factory that returns a fresh SqlConnection when called.
builder.Services.AddTransient<IDbConnection>(sp =>
{
    var configuration = sp.GetRequiredService<IConfiguration>();
    var cs = configuration.GetConnectionString("DefaultConnection")
             ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
    return new SqlConnection(cs);
});

// Register repository 
builder.Services.AddScoped<IUsuarioRepository, UsuarioRepository>(sp =>
    new UsuarioRepository(sp.GetRequiredService<IDbConnection>()));
builder.Services.AddScoped<IIngresoRepository, IngresoRepository>(sp =>
    new IngresoRepository(sp.GetRequiredService<IDbConnection>()));
builder.Services.AddScoped<ICatIngresoRepository, CatIngresoRepository>(sp =>
    new CatIngresoRepository(sp.GetRequiredService<IDbConnection>()));
builder.Services.AddScoped<ICatEgresoRepository, CatEgresoRepository>(sp =>
    new CatEgresoRepository(sp.GetRequiredService<IDbConnection>()));
builder.Services.AddScoped<IEgresoRepository, EgresoRepository>(sp =>
    new EgresoRepository(sp.GetRequiredService<IDbConnection>()));
builder.Services.AddScoped<IPagosRecurrentesRepository, PagosRecurrentesRepository>(sp =>
    new PagosRecurrentesRepository(sp.GetRequiredService<IDbConnection>()));
builder.Services.AddScoped<IMetaFinancieraRepository, MetaFinancieraRepository>(sp =>
    new MetaFinancieraRepository(sp.GetRequiredService<IDbConnection>()));

var app = builder.Build();
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode()
    .AllowAnonymous();

app.Run();