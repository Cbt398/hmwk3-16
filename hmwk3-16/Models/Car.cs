namespace hmwk3_16.Models
{
    public class Car
    {
        public int Id { get; set; }
        public int Year { get; set; }
        public string Make { get; set; }
        public string Model { get; set; }
        public decimal Price { get; set; }
        public CarType CarType { get; set; }
        public bool LeatherSeats { get; set; }
    }

    public enum CarType
    {
        Sedan,
        SUV,
        Truck,
        Van,
        Convertible,
        SportsCar      
    }
}
