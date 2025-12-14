namespace HotelEmployees
{
    public class Hotel
    {
        public string name { get; set; } = "";
        public Employees[]? employees { get; set; } = null;
        public Clients[]? clients { get; set; } = null;

        public Hotel()
        {
            name = "";
            employees = null;
            clients = null;

        }

        public Hotel(string name, Employees[] employees, Clients[] clients)
        {
            this.name = name;
            this.employees = employees;
            this.clients = clients;
        }

        public override string ToString()
        {
            string result = $"Hotel name: {name}\n\nEmployees:\n";

            if (employees != null)
            {
                foreach (var e in employees)
                {
                    result += $"Id: {e.id}, Name: {e.name}, Age: {e.age}, Position: {e.position}\n";
                }
            }

            result += "\nClients:\n";

            if (clients != null)
            {
                foreach (var c in clients)
                {
                    result += $"Id: {c.id}, Name: {c.name}, Age: {c.age}, Room: {c.roomNumber}, Status: {c.status}\n";
                }
            }

            return result;
        }
    }
}

