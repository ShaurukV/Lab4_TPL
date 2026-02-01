using System;
namespace ClassBikeLibrary
{
    public enum BikeType
    {
        Mountain,
        City,
        Road,
        Hybrid,
        Electric,
        BMX
    }

    public class Bike
    {
        // Свойства как в задании
        private string ID { get; set; }
        public string Name { get; set; }
        public string SerialNumber { get; set; }
        public BikeType BikeType { get; set; }

        // Конструктор по умолчанию
        public Bike() { }

        // Метод Create как в задании 3
        public static Bike Create(string id, string name, string serialNumber, BikeType bikeType)
        {
            return new Bike
            {
                ID = id,
                Name = name,
                SerialNumber = serialNumber,
                BikeType = bikeType
            };
        }

        // Метод PrintObject как в задании 3
        public string PrintObject()
        {
            return $"Bike: {Name}, Serial: {SerialNumber}, Type: {BikeType}, ID: {ID}";
        }

        // Дополнительные методы для тестирования
        public string Ride(int distance)
        {
            return $"Bike {Name} rode {distance} km";
        }

        public void ChangeSerialNumber(string newSerial)
        {
            SerialNumber = newSerial;
        }
    } 
}