namespace Tienda.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class ActualizadoModelo : DbMigration
    {
        public override void Up()
        {
            RenameTable(name: "dbo.DetalleFacturas", newName: "DetalleFactura");
        }
        
        public override void Down()
        {
            RenameTable(name: "dbo.DetalleFactura", newName: "DetalleFacturas");
        }
    }
}
