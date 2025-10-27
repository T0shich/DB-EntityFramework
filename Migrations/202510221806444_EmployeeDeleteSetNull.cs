namespace LAB_2_Entity_Framework.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class EmployeeDeleteSetNull : DbMigration
    {
        public override void Up()
        {
            Sql("ALTER TABLE dbo.Orders DROP CONSTRAINT [FK_dbo.Orders_dbo.Employees_EmployeeId]");
            Sql("ALTER TABLE dbo.Orders ADD CONSTRAINT [FK_dbo.Orders_dbo.Employees_EmployeeId] FOREIGN KEY ([EmployeeId]) REFERENCES [dbo].[Employees]([EmpId]) ON DELETE SET NULL");
        }

        public override void Down()
        {
            Sql("ALTER TABLE dbo.Orders DROP CONSTRAINT [FK_dbo.Orders_dbo.Employees_EmployeeId]");
            AddForeignKey("dbo.Orders", "EmployeeId", "dbo.Employees", "EmpId", cascadeDelete: false);
        }
    }
}
