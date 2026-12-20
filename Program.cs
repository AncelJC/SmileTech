using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Authorization;
using Microsoft.EntityFrameworkCore;
using SmileTech.Data;
using SmileTech.Models;
using SmileTech.Repositories;
using SmileTech.Repository;
using SmileTech.Services;

var builder = WebApplication.CreateBuilder(args);

// ---------- Repositorios ----------
builder.Services.AddScoped<EspecialidadRepository>();
builder.Services.AddScoped<OdontologoRepository>();
builder.Services.AddScoped<PacienteRepository>();
builder.Services.AddScoped<CitaRepository>();
builder.Services.AddScoped<RolRepository>();
builder.Services.AddScoped<TratamientoRepository>();
builder.Services.AddScoped<CategoriaTratamientoRepository>();
builder.Services.AddScoped<HorarioOdontologoRepository>();
builder.Services.AddScoped<UsuarioRepository>();
builder.Services.AddScoped<MovimientoInventarioRepository>();
builder.Services.AddScoped<MaterialRepository>();
builder.Services.AddScoped<PresupuestoRepository>();
builder.Services.AddScoped<PresupuestoDetalleRepository>();
builder.Services.AddScoped<HistoriaClinicaRepository>();
builder.Services.AddScoped<DetalleHistoriaRepository>();
builder.Services.AddScoped<OdontogramaRepository>();
builder.Services.AddScoped<PiezaDentalRepository>();
builder.Services.AddScoped<AntecedenteMedicoRepository>();
builder.Services.AddScoped<PagoRepository>();
builder.Services.AddScoped<DetallePagoRepository>();

builder.Services.AddScoped<HomeRepository>();


// ---------- Servicios ----------
builder.Services.AddHttpClient<OpenRouterChatService>();

// ---------- MVC con autorización GLOBAL ----------
builder.Services.AddControllersWithViews(options =>
{
    var policy = new AuthorizationPolicyBuilder()
        .RequireAuthenticatedUser()
        .Build();
    options.Filters.Add(new AuthorizeFilter(policy));
})
.AddSessionStateTempDataProvider();

// ---------- DbContext ----------
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));

// ---------- Session ----------
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromHours(8);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// ---------- Authentication ----------
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Login/Index";
        options.LogoutPath = "/Login/Logout";
        options.AccessDeniedPath = "/Login/AccesoDenegado";
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
        options.SlidingExpiration = true;
        options.Cookie.HttpOnly = true;
        options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
    });

builder.Services.AddAuthorization();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

// ---------- Pipeline ----------
app.Use(async (context, next) =>
{
    context.Response.Headers["Cache-Control"] = "no-cache, no-store, must-revalidate";
    context.Response.Headers["Pragma"] = "no-cache";
    context.Response.Headers["Expires"] = "0";
    await next();
});

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseSession();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Login}/{action=Index}/{id?}");

app.Run();