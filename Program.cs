using Microsoft.EntityFrameworkCore;
using POS_CAFFENIO.Datos;

var builder = WebApplication.CreateBuilder(args);

// Agregar servicios al contenedor.
builder.Services.AddControllersWithViews();

// *************************************************************
// 1. CONFIGURACI�N DE AUTENTICACI�N POR COOKIES
// *************************************************************
builder.Services.AddAuthentication("CookieAuth") // Configuramos el esquema de autenticaci�n principal (basado en Cookies).
    .AddCookie("CookieAuth", options =>
    {
        // Ruta a la que se redirige si el usuario no est� autenticado y accede a una p�gina con [Authorize].
        options.LoginPath = "/Auth/Login";
        // Ruta a la que se redirige si el usuario est� autenticado pero no tiene permisos para el recurso.
        options.AccessDeniedPath = "/Auth/AccesoDenegado";
        // Tiempo de expiraci�n de la cookie de sesi�n (ej. 30 minutos).
        options.ExpireTimeSpan = TimeSpan.FromMinutes(30);
    });

// Se debe agregar el servicio de Autorizaci�n para poder usar el atributo [Authorize] en los controladores.
builder.Services.AddAuthorization();


// Servicio necesario para usar HttpContext.Session para almacenar datos temporales (ej. el carrito de compra).
builder.Services.AddSession();

// Conexi�n a la base de datos SQL Server usando el connection string definido en appsettings.json
builder.Services.AddDbContext<ApplicationDbContext>(options =>
options.UseSqlServer(builder.Configuration.GetConnectionString("conexionSQL")));

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    ApplicationDbContext.Inicializar(db);
}

// Configurar el pipeline de solicitudes HTTP.
if (!app.Environment.IsDevelopment())
{
    // Manejo de errores en producci�n.
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

// Redirige HTTP a HTTPS.
app.UseHttpsRedirection();
// Permite servir archivos est�ticos (CSS, JS, im�genes).
app.UseStaticFiles();

// Define los puntos finales para el enrutamiento.
app.UseRouting();

// *************************************************************
// 2. USO DE MIDDLEWARES EN EL ORDEN CORRECTO
// *************************************************************
// Habilita el uso de la sesi�n (debe ir despu�s de UseRouting).
app.UseSession();

// Estos dos middlewares son cruciales para la seguridad y deben ir DESPU�S de UseRouting() y UseSession().
// Aplica el esquema de autenticaci�n (lee la cookie y establece el usuario en HttpContext).
app.UseAuthentication();
// Aplica las pol�ticas de autorizaci�n (verifica los permisos del usuario).
app.UseAuthorization();


app.MapControllerRoute(
    name: "default",
    // 3. CAMBIAR RUTA POR DEFECTO: 
    // La aplicaci�n inicia en el controlador Auth para forzar el login al inicio.
    pattern: "{controller=Auth}/{action=Login}/{id?}");

app.Run();
