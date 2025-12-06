namespace Onichip.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Initial : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Mascotas",
                c => new
                    {
                        MascotaID = c.Int(nullable: false, identity: true),
                        Nombre = c.String(),
                        Raza = c.String(),
                        Especie = c.String(),
                        FechaNacimiento = c.DateTime(nullable: false),
                        UsuarioID = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.MascotaID)
                .ForeignKey("dbo.Usuarios", t => t.UsuarioID, cascadeDelete: true)
                .Index(t => t.UsuarioID);
            
            CreateTable(
                "dbo.Usuarios",
                c => new
                    {
                        UsuarioID = c.Int(nullable: false, identity: true),
                        Nombre = c.String(),
                        Apellido = c.String(),
                        Email = c.String(),
                        Password = c.String(),
                        Telefono = c.String(),
                        Direccion = c.String(),
                        Rol = c.String(),
                    })
                .PrimaryKey(t => t.UsuarioID);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Mascotas", "UsuarioID", "dbo.Usuarios");
            DropIndex("dbo.Mascotas", new[] { "UsuarioID" });
            DropTable("dbo.Usuarios");
            DropTable("dbo.Mascotas");
        }
    }
}
