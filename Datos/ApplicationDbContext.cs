using POS_CAFFENIO.Models;
using Microsoft.EntityFrameworkCore;

namespace POS_CAFFENIO.Datos
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext()
        {
        }

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // Definición de DbSets
        public DbSet<Categoria> categorias { get; set; }
        public DbSet<DetalleModificador> detalleModificadores { get; set; }
        public DbSet<DetalleVenta> detalleVentas { get; set; }
        public DbSet<Ingrediente> ingredientes { get; set; } 
        public DbSet<Modificador> modificadores { get; set; }
        public DbSet<Producto> productos { get; set; }
        public DbSet<ProductoIngrediente> productoIngredientes { get; set; }
        public DbSet<Usuario> usuarios { get; set; }
        public DbSet<Venta> ventas { get; set; }

        //Inicializador de la base de datos para crear un usuario administrador por defecto
        public static void Inicializar(ApplicationDbContext context)
        {
            // Asegura que la BD esté creada / migraciones aplicadas
            context.Database.EnsureCreated();

            // EnsureCreated no actualiza bases ya existentes; conservamos la compatibilidad
            // agregando la columna nueva sin borrar los datos del catálogo.
            context.Database.ExecuteSqlRaw(@"
                IF COL_LENGTH('productos', 'ImagenUrl') IS NULL
                    ALTER TABLE productos ADD ImagenUrl nvarchar(260) NULL;");

            // Verifica si ya existe al menos un usuario
            if (context.usuarios.Any())
            {
                return; // La BD ya tiene datos
            }

            // Crea el administrador por defecto
            var admin = new Usuario
            {
                Nombre = "Administrador",
                // Aplica el hash de la contraseña por defecto
                Contrasena = BCrypt.Net.BCrypt.HashPassword("Admin123"),
                Rol = RolesSistema.Administrador
            };

            context.usuarios.Add(admin);
            context.SaveChanges();
        }
    



protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<ProductoIngrediente>()
                .HasKey(pi => new { pi.ProductoId, pi.IngredienteId });

            modelBuilder.Entity<ProductoIngrediente>()
                .HasOne(pi => pi.Producto)
                .WithMany(p => p.Receta)
                .HasForeignKey(pi => pi.ProductoId);

            modelBuilder.Entity<ProductoIngrediente>()
                .HasOne(pi => pi.Ingrediente)
                .WithMany(i => i.ProductosReceta) 
                .HasForeignKey(pi => pi.IngredienteId);

            modelBuilder.Entity<DetalleModificador>()
                .HasKey(dm => new { dm.DetalleVentaId, dm.ModificadorId });

            modelBuilder.Entity<DetalleModificador>()
                .HasOne(dm => dm.DetalleVenta)
                .WithMany(dv => dv.ModificadoresAplicados)
                .HasForeignKey(dm => dm.DetalleVentaId);

            modelBuilder.Entity<DetalleModificador>()
                .HasOne(dm => dm.Modificador)
                .WithMany(m => m.DetallesVentaModificadores)
                .HasForeignKey(dm => dm.ModificadorId);

            modelBuilder.Entity<Producto>()
                .HasOne(p => p.Categoria)      
                .WithMany(c => c.Productos)     
                .HasForeignKey(p => p.CategoriaId); 

            modelBuilder.Entity<DetalleVenta>()
                .Property(a => a.PrecioUnitario)
                .HasColumnType("decimal(18,2)")
                .HasPrecision(18, 2);

            modelBuilder.Entity<DetalleVenta>()
                .Property(a => a.Subtotal)
                .HasColumnType("decimal(18,2)")
                .HasPrecision(18, 2);

            modelBuilder.Entity<Modificador>()
                .Property(a => a.PrecioAdicional)
                .HasColumnType("decimal(18,2)")
                .HasPrecision(18, 2);

            modelBuilder.Entity<Producto>()
                .Property(a => a.PrecioBase)
                .HasColumnType("decimal(18,2)")
                .HasPrecision(18, 2);

            modelBuilder.Entity<ProductoIngrediente>()
                .Property(a => a.CantidadRequerida)
                .HasColumnType("decimal(18,2)")
                .HasPrecision(18, 2);

            modelBuilder.Entity<Venta>()
                .Property(a => a.Total)
                .HasColumnType("decimal(18,2)")
                .HasPrecision(18, 2);
        }
    }
}
