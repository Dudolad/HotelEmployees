namespace HotelEmployees
{
    public class HotelContext
    {
        private Hotel? hotel { get; set; }
        public Hotel Init()
        {
            hotel = new Hotel();
            Employees[] employees =
            {
                new Employees{ id = 1, name = "Alex", age = 25, position = "Manager" },
                new Employees{ id = 2, name = "Bob", age = 33, position = "Cook" },
                new Employees{ id = 3, name = "Arnold", age = 37, position = "Security" },
                new Employees{ id = 4, name = "Tom", age = 21, position = "Partener" },
                new Employees{ id = 5, name = "Sara", age = 40, position = "Sister main" }
            };

            Clients[] clients =
            {
                new Clients{ id = 1, name = "Piter", age = 24, roomNumber = 322, status = "VIP" },
                new Clients{ id = 2, name = "Sergey", age = 48, roomNumber = 111, status = "client" },
                new Clients{ id = 3, name = "Silvester", age = 52, roomNumber = 112, status = "client" }
            };

            hotel.name = "Ostoria";
            hotel.employees = employees;
            hotel.clients = clients;

            return hotel;

        }
    }
}
