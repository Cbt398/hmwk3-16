using Microsoft.Data.SqlClient;

namespace hmwk3_16.Models
{
    public class CarManager
    {
        private string _connectionString;

        public CarManager(string connectionString)
        {
            _connectionString = connectionString;
        }

        public void AddCar(Car car)
        {
            using var connection = new SqlConnection(_connectionString);
            var cmd = connection.CreateCommand();
            cmd.CommandText = "INSERT INTO Car (Make, Model, Year, Price, CarType, LeatherSeats) VALUES (@make, @model, @year, @Price, @carType, @leatherSeats)";
            cmd.Parameters.AddWithValue("@make", car.Make);
            cmd.Parameters.AddWithValue("@model", car.Model);
            cmd.Parameters.AddWithValue("@year", car.Year);
            cmd.Parameters.AddWithValue("@price", car.Price);
            cmd.Parameters.AddWithValue("@cartype", car.CarType);
            cmd.Parameters.AddWithValue("@leatherSeats", car.LeatherSeats);
            connection.Open();
            cmd.ExecuteNonQuery();
        }

        public List<Car> GetCars()
        {
            using var connection = new SqlConnection(_connectionString);
            var cmd = connection.CreateCommand();
            cmd.CommandText = "SELECT * FROM Car";
            connection.Open();

            var reader = cmd.ExecuteReader();
            var cars = new List<Car>();
            while (reader.Read())
            {
                cars.Add(new Car
                {
                    Make = (string)reader["Make"],
                    Model = (string)reader["Model"],
                    Year = (int)reader["Year"],
                    Price = (decimal)reader["Price"],
                    CarType = (CarType)reader["CarType"],
                    LeatherSeats = (bool)reader["LeatherSeats"]
                });
            }
            connection.Close();
            return cars;
        }

        public List<Car> GetCars(string sort)
        {
            var cars = GetCars();

            if (sort == "asc")
            {
                return cars.OrderBy(c => c.Year).ToList();
            }
            if (sort == "desc")
            {
                return cars.OrderByDescending(c => c.Year).ToList();
            }

            return cars;
        }

    }

}
