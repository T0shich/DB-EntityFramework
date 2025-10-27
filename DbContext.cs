using System.Data.Entity;

namespace LAB_2_Entity_Framework
{
    public class ApplicationContext : DbContext
    {
        public ApplicationContext()
            : base("name=DefaultConnection")
        {
        }

        public DbSet<Dish> Dishes { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<Employee> Employees { get; set; }
        public DbSet<OrderDish> OrderDishes { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Order>()
                .HasOptional(o => o.Employee)
                .WithMany(e => e.Orders)
                .HasForeignKey(o => o.EmployeeId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Order>()
                .Property(o => o.EmployeeId)
                .IsOptional();

            modelBuilder.Entity<OrderDish>()
                .HasKey(od => new { od.OrderId, od.DishId });
            modelBuilder.Entity<OrderDish>()
                .HasRequired(od => od.Order)
                .WithMany(o => o.OrderDishes)
                .HasForeignKey(od => od.OrderId);
            modelBuilder.Entity<OrderDish>()
                .HasRequired(od => od.Dish)
                .WithMany(d => d.OrderDishes)
                .HasForeignKey(od => od.DishId);

            base.OnModelCreating(modelBuilder);
        }
    }


}
