using Microsoft.EntityFrameworkCore;
using POS_CAFFENIO.Datos;

var builder = WebApplication.CreateBuilder(args);

// Agregar servicios al contenedor.
builder.Services.AddControllersWithViews();

// *************************************************************
// 1. CONFIGURACIÓN DE AUTENTICACIÓN POR COOKIES
// *************************************************************
builder.Services.AddAuthentication("CookieAuth") // Configuramos el esquema de autenticación principal (basado en Cookies).
    .AddCookie("CookieAuth", options =>
    {
        // Ruta a la que se redirige si el usuario no está autenticado y accede a una página con [Authorize].
        options.LoginPath = "/Auth/Login";
        // Ruta a la que se redirige si el usuario está autenticado pero no tiene permisos para el recurso.
        options.AccessDeniedPath = "/Auth/AccesoDenegado";
        // Tiempo de expiración de la cookie de sesión (ej. 30 minutos).
        options.ExpireTimeSpan = TimeSpan.FromMinutes(30);
    });

// Se debe agregar el servicio de Autorización para poder usar el atributo [Authorize] en los controladores.
builder.Services.AddAuthorization();


// Servicio necesario para usar HttpContext.Session para almacenar datos temporales (ej. el carrito de compra).
builder.Services.AddSession();

// Conexión a la base de datos SQL Server usando el connection string definido en appsettings.json
builder.Services.AddDbContext<ApplicationDbContext>(options =>
options.UseSqlServer(builder.Configuration.GetConnectionString("conexionSQL")));

var app = builder.Build();

// Configurar el pipeline de solicitudes HTTP.
if (!app.Environment.IsDevelopment())
{
    // Manejo de errores en producción.
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

// Redirige HTTP a HTTPS.
app.UseHttpsRedirection();
// Permite servir archivos estáticos (CSS, JS, imágenes).
app.UseStaticFiles();

// Define los puntos finales para el enrutamiento.
app.UseRouting();

// *************************************************************
// 2. USO DE MIDDLEWARES EN EL ORDEN CORRECTO
// *************************************************************
// Habilita el uso de la sesión (debe ir después de UseRouting).
app.UseSession();

// Estos dos middlewares son cruciales para la seguridad y deben ir DESPUÉS de UseRouting() y UseSession().
// Aplica el esquema de autenticación (lee la cookie y establece el usuario en HttpContext).
app.UseAuthentication();
// Aplica las políticas de autorización (verifica los permisos del usuario).
app.UseAuthorization();


app.MapControllerRoute(
    name: "default",
    // 3. CAMBIAR RUTA POR DEFECTO: 
    // La aplicación inicia en el controlador Auth para forzar el login al inicio.
    pattern: "{controller=Auth}/{action=Login}/{id?}");

app.Run();