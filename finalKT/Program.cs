using System;
using System.Collections.Generic;
using System.Linq;
using System.Management.Instrumentation;
using System.Text;
using System.Threading.Tasks;

namespace finalKT
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Vehicle> transportList = new List<Vehicle>();

            Car myCar = new Car("Toyota", "Camry", 2020, 4);
            Motorcycle myMoto = new Motorcycle("Harley-Davidson", "Sportster", 2018, false);

            Car suzukiJimny = new Car("Suzuki", "Jimny", 2024, 3);
            Motorcycle yamahaR1 = new Motorcycle("Yamaha", "YZF-R1", 2023, false);

            transportList.Add(myCar);
            transportList.Add(myMoto);
            transportList.Add(suzukiJimny);
            transportList.Add(yamahaR1);

            foreach (Vehicle vehicle in transportList)
            {
                Console.WriteLine("Информация о транспорте");
                Console.WriteLine(vehicle.GetInfo());
                vehicle.StartEngine();

                if (vehicle is IDrivable drivable)
                {
                    drivable.Drive();
                }

                Console.WriteLine();
            }
            myCar.Brand = "Honda";
            Console.WriteLine($"Марка автомобиля изменена на: {myCar.Brand}");

            Console.ReadLine();
        }
    }

    public interface IDrivable
    {
        void Drive();
    }

    public abstract class Vehicle
    {
        protected string brand;
        protected string model;
        protected int year;

        public Vehicle(string brand, string model, int year)
        {
            this.brand = brand;
            this.model = model;
            this.year = year;
        }

        public string Brand
        {
            get { return brand; }
            set { brand = value; }
        }

        public string Model
        {
            get { return model; }
            set { model = value; }
        }

        public int Year
        {
            get { return year; }
            set { year = value; }
        }

        public abstract void StartEngine();

        public virtual string GetInfo()
        {
            return $"Марка: {brand}, Модель: {model}, Год выпуска: {year}";
        }
    }

    public class Car : Vehicle, IDrivable
    {
        private int numberOfDoors;

        public int NumberOfDoors
        {
            get { return numberOfDoors; }
            set { numberOfDoors = value; }
        }

        public Car(string brand, string model, int year, int numberOfDoors)
            : base(brand, model, year)
        {
            this.numberOfDoors = numberOfDoors;
        }

        public override void StartEngine()
        {
            Console.WriteLine($"Двигатель автомобиля {brand} {model} заведён.");
        }

        public override string GetInfo()
        {
            return base.GetInfo() + $", Количество дверей: {numberOfDoors}";
        }

        public void Drive()
        {
            Console.WriteLine($"Автомобиль {brand} {model} едет по дороге.");
        }
    }

    public class Motorcycle : Vehicle, IDrivable
    {
        private bool hasSidecar;

        public bool HasSidecar
        {
            get { return hasSidecar; }
            set { hasSidecar = value; }
        }

        public Motorcycle(string brand, string model, int year, bool hasSidecar)
            : base(brand, model, year)
        {
            this.hasSidecar = hasSidecar;
        }

        public override void StartEngine()
        {
            Console.WriteLine($"Двигатель мотоцикла {brand} {model} заведён.");
        }

        public override string GetInfo()
        {
            string sidecarInfo = hasSidecar ? "с коляской" : "без коляски";
            return base.GetInfo() + $", Наличие коляски: {sidecarInfo}";
        }

        public void Drive()
        {
            Console.WriteLine($"Мотоцикл {brand} {model} едет по дороге.");
        }
    }
}

