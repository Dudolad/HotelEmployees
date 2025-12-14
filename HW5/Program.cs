using HotelEmployees;
using System;

namespace HW5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            HotelService service = new HotelService();

            Console.WriteLine(service.hotel);

            Console.WriteLine("\nSearch employee by ID = 2:");
            Employees emp = service.EmployeeById(2);
            if (emp != null)
            {
                Console.WriteLine($"{emp.name}, {emp.position}");
            }

            Console.WriteLine("\nSearch client by ID = 1:");
            Clients client = service.ClientById(1);
            if (client != null)
            {
                Console.WriteLine($"{client.name}, Room {client.roomNumber}, {client.status}");
            }

            Console.ReadKey();
        }
    }
}
