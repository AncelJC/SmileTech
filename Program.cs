using Microsoft.EntityFrameworkCore;
using SmileTech.Data;
using SmileTech.Repository;
using SmileTech.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddScoped<EspecialidadRepository>();
builder.Services.AddScoped<OdontologoRepository>();
builder.Services.AddScoped<PacienteRepository>();
builder.Services.AddScoped<CitaRepository>();
builder.Services.AddScoped<TratamientoRepository>();
builder.Services.AddScoped<CategoriaTratamientoRepository>();
builder.Services.AddScoped<HorarioOdontologoRepository>();
builder.Services.AddScoped<UsuarioRepository>();

// Chat IA: servicio de OpenRouter (la API key se coloca en appsettings.json).
builder.Services.AddHttpClient<OpenRouterChatService>();

// Add services to the container.
builder.Services.AddControllersWithViews().AddSessionStateTempDataProvider();


// ==========================================
// 3. CONEXIÓN A SQL SERVER
// ==========================================
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddSession();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseSession();
app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Login}/{action=Index}/{id?}");

app.Use(async (context, next) =>
{
    context.Response.Headers["Cache-Control"] = "no-cache, no-store, must-revalidate";
    context.Response.Headers["Pragma"] = "no-cache";
    context.Response.Headers["Expires"] = "0";
    await next();
});

app.Run();
