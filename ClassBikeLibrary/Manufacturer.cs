namespace ClassBikeLibrary
{
    public class Manufacturer
    {
        // Свойства как в задании
        public string Name { get; set; }
        public string Address { get; set; }
        private bool IsAChildCompany { get; set; }

        // Конструктор по умолчанию
        public Manufacturer() { }

        // Метод Create как в задании 3
        public static Manufacturer Create(string name, string address, bool isChildCompany)
        {
            return new Manufacturer
            {
                Name = name,
                Address = address,
                IsAChildCompany = isChildCompany
            };
        }

        // Метод PrintObject как в задании 3
        public string PrintObject()
        {
            string childStatus = IsAChildCompany ? "Child Company" : "Independent";
            return $"Manufacturer: {Name}, Address: {Address}, Status: {childStatus}";
        }

        // Дополнительные методы для тестирования
        public string GetInfo()
        {
            return $"Manufacturer {Name} located at {Address}";
        }

        public void Relocate(string newAddress)
        {
            Address = newAddress;
        }
    }
}