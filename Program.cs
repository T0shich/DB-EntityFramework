using System;
using System.Linq;
using System.Data.Entity;
using System.Threading;

namespace LAB_2_Entity_Framework
{
    class Program
    {
        static void Main(string[] args)
        {
            Database.SetInitializer(new DropCreateDatabaseIfModelChanges<ApplicationContext>());

            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== МЕНЮ ===");
                Console.WriteLine("1. Добавить запись");
                Console.WriteLine("2. Просмотреть таблицы");
                Console.WriteLine("3. Редактировать запись");
                Console.WriteLine("4. Удалить запись");
                Console.WriteLine("0. Выход");
                Console.Write("Выбор: ");

                var choice = Console.ReadLine();
                switch (choice)
                {
                    case "1": AddRecord(); break;
                    case "2": ViewTables(); break;
                    case "3": EditRecord(); break;
                    case "4": DeleteRecord(); break;
                    case "0": return;
                    default: Console.WriteLine("Неверный ввод"); Console.ReadKey(); break;
                }
            }
        }

        static void AddRecord()
        {
            using (var db = new ApplicationContext())
            {
                Console.Clear();
                Console.WriteLine("Куда добавить?");
                Console.WriteLine("1. Блюдо");
                Console.WriteLine("2. Сотрудник");
                Console.WriteLine("3. Заказ");
                Console.WriteLine("4. Связь Заказ-Блюдо");
                Console.Write("Выбор: ");
                var choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        Console.Write("Название блюда: ");
                        string dishName = Console.ReadLine();
                        Console.Write("Цена: ");
                        decimal price = decimal.Parse(Console.ReadLine());
                        db.Dishes.Add(new Dish { Name = dishName, Price = price });
                        db.SaveChanges();
                        Console.WriteLine("Блюдо добавлено!");
                        break;

                    case "2":
                        Console.Write("Имя сотрудника: ");
                        string empName = Console.ReadLine();
                        Console.Write("Должность: ");
                        string position = Console.ReadLine();
                        db.Employees.Add(new Employee { Name = empName, Position = position });
                        db.SaveChanges();
                        Console.WriteLine("Сотрудник добавлен!");
                        break;

                    case "3":
                        if (!db.Employees.Any())
                        {
                            Console.WriteLine("Нет сотрудников для привязки к заказу!");
                            break;
                        }
                        Console.Write("Имя клиента: ");
                        string customer = Console.ReadLine();
                        Console.WriteLine("Выберите сотрудника по ID:");
                        foreach (var e in db.Employees.ToList())
                            Console.WriteLine($"{e.EmpId}: {e.Name} ({e.Position})");
                        int empId = int.Parse(Console.ReadLine());
                        db.Orders.Add(new Order { CustomerName = customer, OrderDate = DateTime.Now, EmployeeId = empId });
                        db.SaveChanges();
                        Console.WriteLine("Заказ добавлен!");
                        break;

                    case "4":
                        if (!db.Orders.Any() || !db.Dishes.Any())
                        {
                            Console.WriteLine("Нет заказов или блюд для добавления в связь!");
                            break;
                        }
                        Console.WriteLine("Выберите заказ по ID:");
                        foreach (var o in db.Orders.Include(x => x.Employee).ToList())
                            Console.WriteLine($"{o.Id}: {o.CustomerName} - {o.OrderDate}, Сотрудник: {o.Employee?.Name}");
                        int orderId = int.Parse(Console.ReadLine());

                        Console.WriteLine("Выберите блюдо по ID:");
                        foreach (var d in db.Dishes.ToList())
                            Console.WriteLine($"{d.DishId}: {d.Name} - {d.Price}");
                        int dishId = int.Parse(Console.ReadLine());

                        Console.Write("Количество: ");
                        int qty = int.Parse(Console.ReadLine());

                        var existing = db.OrderDishes.Find(orderId, dishId);
                        if (existing != null)
                        {
                            existing.Quantity += qty;
                        }
                        else
                        {
                            db.OrderDishes.Add(new OrderDish { OrderId = orderId, DishId = dishId, Quantity = qty });
                        }
                        db.SaveChanges();
                        Console.WriteLine("Связь заказ-блюдо добавлена!");
                        break;
                }

                Console.WriteLine("\nНажмите любую клавишу для продолжения...");
                Console.ReadKey();
            }
        }


        static void ViewTables()
        {
            using (var db = new ApplicationContext())
            {
                Console.Clear();
                Console.WriteLine("Выберите таблицу:");
                Console.WriteLine("1. Dishes");
                Console.WriteLine("2. Employees");
                Console.WriteLine("3. Orders");
                Console.WriteLine("4. OrderDishes");
                Console.Write("Выбор: ");
                var choice = Console.ReadLine();

                Console.Clear();
                switch (choice)
                {
                    case "1":
                        foreach (var d in db.Dishes.ToList())
                            Console.WriteLine($"{d.DishId}: {d.Name} - {d.Price} руб.");
                        break;

                    case "2":
                        foreach (var e in db.Employees.ToList())
                            Console.WriteLine($"{e.EmpId}: {e.Name} ({e.Position})");
                        break;

                    case "3":

                        var orders = db.Orders.Include(o => o.Employee).ToList();
                        foreach (var o in orders)
                        {
                            Console.WriteLine($"{o.Id}: {o.CustomerName} - {o.OrderDate}, Сотрудник: {o.Employee?.Name}");
                        }
                        break;

                    case "4":
                        var grouped = db.OrderDishes
                            .Include(x => x.Order)
                            .Include(x => x.Dish)
                            .ToList()
                            .GroupBy(od => od.OrderId);


                        foreach (var group in grouped)
                        {
                            var firstItem = group.First();
                            Console.WriteLine($"Заказ {group.Key}  — Заказчик: {firstItem.Order.CustomerName}");

                            foreach (var item in group)
                            {
                                Console.WriteLine($"\t{item.Dish.Name} — {item.Quantity}");
                            }
                        }
                        break;
                }
                Console.WriteLine("\nНажмите любую клавишу...");
                Console.ReadKey();
            }
        }

        static void EditRecord()
        {
            using (var db = new ApplicationContext())
            {
                Console.Clear();
                Console.WriteLine("Что редактировать?");
                Console.WriteLine("1. Блюдо");
                Console.WriteLine("2. Сотрудник");
                Console.WriteLine("3. Заказ");
                Console.WriteLine("4. OrderDish");
                var choice = Console.ReadLine();

                Console.Clear();
                switch (choice)
                {
                    case "1":
                        Console.WriteLine("=== Таблица: Dishes ===");
                        if (!db.Dishes.Any())
                        {
                            Console.WriteLine("Таблица пуста");
                            break;
                        }
                        foreach (var d in db.Dishes.ToList())
                            Console.WriteLine($"{d.DishId}: {d.Name} - {d.Price} руб.");

                        Console.Write("\nВведите ID блюда для редактирования: ");
                        int id1 = int.Parse(Console.ReadLine());
                        var dish = db.Dishes.Find(id1);
                        if (dish != null)
                        {
                            Console.Write("Новое название: ");
                            dish.Name = Console.ReadLine();
                            Console.Write("Новая цена: ");
                            dish.Price = decimal.Parse(Console.ReadLine());
                            db.SaveChanges();
                            Console.WriteLine("Блюдо обновлено!");
                        }
                        else
                        {
                            Console.WriteLine("Блюдо не найдено!");
                        }
                        break;

                    case "2":
                        Console.WriteLine("=== Таблица: Employees ===");
                        if (!db.Employees.Any())
                        {
                            Console.WriteLine("Таблица пуста");
                            break;
                        }
                        foreach (var e in db.Employees.ToList())
                            Console.WriteLine($"{e.EmpId}: {e.Name} ({e.Position})");

                        Console.Write("\nВведите ID сотрудника для редактирования: ");
                        int id2 = int.Parse(Console.ReadLine());
                        var emp = db.Employees.Find(id2);
                        if (emp != null)
                        {
                            Console.Write("Новое имя: ");
                            emp.Name = Console.ReadLine();
                            Console.Write("Новая должность: ");
                            emp.Position = Console.ReadLine();
                            db.SaveChanges();
                            Console.WriteLine("Сотрудник обновлён!");
                        }
                        else
                        {
                            Console.WriteLine("Сотрудник не найден!");
                        }
                        break;

                    case "3":
                        Console.WriteLine("=== Таблица: Orders ===");
                        if (!db.Orders.Any())
                        {
                            Console.WriteLine("Таблица пуста");
                            break;
                        }
                        foreach (var o in db.Orders.Include(x => x.Employee).ToList())
                            Console.WriteLine($"{o.Id}: {o.CustomerName} - {o.OrderDate}, Сотрудник: {o.Employee?.Name}");

                        Console.Write("\nВведите ID заказа для редактирования: ");
                        int id3 = int.Parse(Console.ReadLine());
                        var order = db.Orders.Find(id3);
                        if (order != null)
                        {
                            Console.Write("Новое имя клиента: ");
                            order.CustomerName = Console.ReadLine();
                            db.SaveChanges();
                            Console.WriteLine("Заказ обновлён!");
                        }
                        else
                        {
                            Console.WriteLine("Заказ не найден!");
                        }
                        break;

                    case "4":
                        Console.WriteLine("=== Таблица: OrderDishes ===");
                        if (!db.OrderDishes.Any())
                        {
                            Console.WriteLine("Таблица пуста");
                            break;
                        }
                        foreach (var od in db.OrderDishes.Include(x => x.Order).Include(x => x.Dish).ToList())
                            Console.WriteLine($"OrderId: {od.OrderId} — DishId: {od.DishId} ({od.Dish.Name}) x {od.Quantity}");

                        Console.Write("\nВведите OrderId для редактирования: ");
                        int oidEdit = int.Parse(Console.ReadLine());
                        Console.Write("Введите DishId для редактирования: ");
                        int didEdit = int.Parse(Console.ReadLine());

                        var odEdit = db.OrderDishes.Find(oidEdit, didEdit);
                        if (odEdit != null)
                        {
                            Console.Write("Новое количество: ");
                            odEdit.Quantity = int.Parse(Console.ReadLine());
                            db.SaveChanges();
                            Console.WriteLine("Связь обновлена!");
                        }
                        else
                        {
                            Console.WriteLine("Связь не найдена!");
                        }
                        break;

                }

                Console.WriteLine("\nНажмите любую клавишу для продолжения...");
                Console.ReadKey();
            }
        }

        static void DeleteRecord()
        {
            using (var db = new ApplicationContext())
            {
                Console.Clear();
                Console.WriteLine("Что удалить?");
                Console.WriteLine("1. Блюдо");
                Console.WriteLine("2. Сотрудник");
                Console.WriteLine("3. Заказ");
                Console.WriteLine("4. OrderDish");
                var choice = Console.ReadLine();

                Console.Clear();
                switch (choice)
                {
                    case "1":
                        Console.WriteLine("=== Таблица: Dishes ===");
                        if (!db.Dishes.Any())
                        {
                            Console.WriteLine("Таблица пуста");
                            break;
                        }
                        foreach (var d in db.Dishes.ToList())
                            Console.WriteLine($"{d.DishId}: {d.Name} - {d.Price} руб.");

                        Console.Write("\nВведите ID блюда для удаления: ");
                        int id1 = int.Parse(Console.ReadLine());
                        var dish = db.Dishes.Find(id1);
                        if (dish != null)
                        {
                            db.Dishes.Remove(dish);
                            db.SaveChanges();
                            Console.WriteLine("Блюдо удалено!");
                        }
                        else
                        {
                            Console.WriteLine("Блюдо не найдено!");
                        }
                        break;

                    case "2":
                        Console.WriteLine("=== Таблица: Employees ===");
                        if (!db.Employees.Any())
                        {
                            Console.WriteLine("Таблица пуста");
                            break;
                        }
                        foreach (var e in db.Employees.ToList())
                            Console.WriteLine($"{e.EmpId}: {e.Name} ({e.Position})");

                        Console.Write("\nВведите ID сотрудника для удаления: ");
                        int id2 = int.Parse(Console.ReadLine());
                        var emp = db.Employees.Find(id2);
                        if (emp != null)
                        {
                            db.Employees.Remove(emp);
                            db.SaveChanges();
                            Console.WriteLine("Сотрудник удалён, заказы сохранены!");
                        }
                        else
                        {
                            Console.WriteLine("Сотрудник не найден!");
                        }
                        break;


                    case "3":
                        Console.WriteLine("=== Таблица: Orders ===");
                        if (!db.Orders.Any())
                        {
                            Console.WriteLine("Таблица пуста");
                            break;
                        }
                        foreach (var o in db.Orders.Include(x => x.Employee).ToList())
                            Console.WriteLine($"{o.Id}: {o.CustomerName} - {o.OrderDate}, Сотрудник: {o.Employee?.Name}");

                        Console.Write("\nВведите ID заказа для удаления: ");
                        int id3 = int.Parse(Console.ReadLine());
                        var order = db.Orders.Find(id3);
                        if (order != null)
                        {
                            db.Orders.Remove(order);
                            db.SaveChanges();
                            Console.WriteLine("Заказ удалён!");
                        }
                        else
                        {
                            Console.WriteLine("Заказ не найден!");
                        }
                        break;

                    case "4":
                        Console.WriteLine("=== Таблица: OrderDishes ===");
                        if (!db.OrderDishes.Any())
                        {
                            Console.WriteLine("Таблица пуста");
                            break;
                        }
                        foreach (var od in db.OrderDishes.Include(x => x.Order).Include(x => x.Dish).ToList())
                            Console.WriteLine($"OrderId: {od.OrderId} — DishId: {od.DishId} ({od.Dish.Name}) x {od.Quantity}");

                        Console.Write("\nВведите OrderId для удаления: ");
                        int oid = int.Parse(Console.ReadLine());
                        Console.Write("Введите DishId для удаления: ");
                        int did = int.Parse(Console.ReadLine());

                        var orderDish = db.OrderDishes.Find(oid, did);
                        if (orderDish != null)
                        {
                            db.OrderDishes.Remove(orderDish);
                            db.SaveChanges();
                            Console.WriteLine("Связь удалена!");
                        }
                        else
                        {
                            Console.WriteLine("Связь не найдена!");
                        }
                        break;

                }

                Console.WriteLine("\nНажмите любую клавишу для продолжения...");
                Console.ReadKey();


            }
        }
    }
}
