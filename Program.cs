using LoginPractica.datos;
using LoginPractica.Database;
var builder = WebApplication.CreateBuilder(args);
var cadena = builder.Configuration.GetConnectionString("CadenaSQL");
builder.Services.AddSingleton<Conexion>(new Conexion(cadena));
builder.Services.AddScoped<daoUsuarios>();

//Funcionar como api

// Add services to the container.
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=usuarios}/{action=Inicio}/{id?}")
    .WithStaticAssets();

app.Run();
