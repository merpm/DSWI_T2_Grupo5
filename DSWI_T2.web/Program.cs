
using DSWI_T2.web.Data;
using DSWI_T2.web.Interfaces;
using DSWI_T2.web.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// 1. Registrar MVC.
builder.Services.AddControllersWithViews();

// 2. Configurar conexión a SQL Server.
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")
    )
);

// 3. Registrar servicios mediante inyección de dependencias.
builder.Services.AddScoped<IStudentService, StudentService>();

var app = builder.Build();

// 4. Configurar el pipeline HTTP.
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();

// Archivos estáticos de wwwroot.
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

// 5. Configurar ruta MVC.
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}"
);

// 6. Iniciar aplicación.
app.Run();
