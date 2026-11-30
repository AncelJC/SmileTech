using Microsoft.EntityFrameworkCore;
using SmileTech.Data;
using SmileTech.Repository;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddScoped<EspecialidadRepository>();
builder.Services.AddScoped<OdontologoRepository>();
builder.Services.AddScoped<PacienteRepository>();
builder.Services.AddScoped<CitaRepository>();
builder.Services.AddScoped<TratamientoRepository>();
builder.Services.AddScoped<CategoriaTratamientoRepository>();
builder.Services.AddScoped<HorarioOdontologoRepository>();

// Add services to the container.
builder.Services.AddControllersWithViews();

// ==========================================
// 3. CONEXIÓN A SQL SERVER
// ==========================================
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));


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

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
