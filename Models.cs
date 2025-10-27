using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LAB_2_Entity_Framework
{
   
        public class Dish
        {
            [Key]
            public int DishId { get; set; }
            public string Name { get; set; }
            public decimal Price { get; set; }

            public ICollection<OrderDish> OrderDishes { get; set; }
        }

        public class Order
        {
            [Key]
            public int Id { get; set; }
            public DateTime OrderDate { get; set; }
            public string CustomerName { get; set; }

            public int? EmployeeId { get; set; }
            public virtual Employee Employee { get; set; }

            public ICollection<OrderDish> OrderDishes { get; set; }
        }

        public class Employee
        {
            [Key]
            public int EmpId { get; set; }
            public string Name { get; set; }
            public string Position { get; set; }

            public ICollection<Order> Orders { get; set; }
        }

        public class OrderDish
        {
            [Key, Column(Order = 0)]
            public int OrderId { get; set; }

            [Key, Column(Order = 1)]
            public int DishId { get; set; }

            public int Quantity { get; set; }

            public virtual Order Order { get; set; }
            public virtual Dish Dish { get; set; }
        }


}
