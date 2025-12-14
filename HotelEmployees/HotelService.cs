namespace HotelEmployees
{
    public class HotelService
    {
        private HotelContext dbContext { get; set; }
        public Hotel hotel { get; set; }
        public Employees[]? employees { get; set; }
        public Clients[]? clients { get; set; }

        public HotelService()
        {
            dbContext = new HotelContext();
            hotel = dbContext.Init();
            employees = hotel.employees;
            clients = hotel.clients;
        }

        public Employees? EmployeeById(int id)
        {
            foreach (var e in employees)
            {
                if (e.id == id)
                    return e;
            }
            return null;
        }

        public Clients? ClientById(int id)
        {
            foreach (var c in clients)
            {
                if (c.id == id)
                    return c;
            }
            return null;
        }
    }
}
