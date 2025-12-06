namespace Onichip.Migrations
{
    using System;
    using System.Data.Entity;
    using System.Data.Entity.Migrations;
    using System.Linq;
    using Onichip.Models;

    internal sealed class Configuration : DbMigrationsConfiguration<Onichip.Models.OnichipDbContext>
    {
        public Configuration()
        {
            AutomaticMigrationsEnabled = false;
        }

        protected override void Seed(Onichip.Models.OnichipDbContext context)
        {
            // Admin principal
            if (!context.Usuarios.Any(u => u.Email == "kevin.roman@onichip.com"))
            {
                context.Usuarios.Add(new Usuario
                {
                    Nombre = "Kevin Ariel",
                    Apellido = "Román",
                    Email = "kevin.roman@onichip.com",
                    Password = "Admin123",
                    Rol = "Admin",
                    Telefono = "0985962359",
                    Direccion = "Solanda"
                });
            }

            // Segundo Admin
            if (!context.Usuarios.Any(u => u.Email == "anthony.guaygua@onichip.com"))
            {
                context.Usuarios.Add(new Usuario
                {
                    Nombre = "Anthony Jesus",
                    Apellido = "Guaygua",
                    Email = "anthony.guaygua@onichip.com",
                    Password = "admin123",
                    Rol = "Admin",
                    Telefono = "0983499227",
                    Direccion = "La Carolina"
                });
            }

            // Tercer Admin
            if (!context.Usuarios.Any(u => u.Email == "edwin.vinueza@onichip.com"))
            {
                context.Usuarios.Add(new Usuario
                {
                    Nombre = "Edwin Alexander",
                    Apellido = "Vinueza",
                    Email = "edwin.vinueza@onichip.com",
                    Password = "admin123",
                    Rol = "Admin",
                    Telefono = "    0987608085",
                    Direccion = "Quitumbe"
                });
            }

            context.SaveChanges();
        }

    }
}
