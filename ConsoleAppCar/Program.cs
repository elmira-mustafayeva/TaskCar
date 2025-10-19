

using ConsoleAppCar;

class Program
{
    public static string[] carBrands = { "BMW", "Mercedes", "Hundai", "Nissan", "Kia" };
    static void Main(string[] args)
    {
        Console.WriteLine("Yeni avtomobil elave etmek ucun - 1 ");
        Console.WriteLine("Brende gore avtomobilin olub-olmadigini yoxlamaq ucun - 2");
        Console.WriteLine("Bu brendde avtomobil elave ede bilib-bilmeyeceyini yoxlamaq ucun - 3");
        string userAnswer = Console.ReadLine();
        switch (userAnswer)
        {
            case "1":
                CreateNewCar();
                break;
            case "2":
                string result = CheckIfBrandExists();
                Console.WriteLine(result);
                break;
            case "3":
                Console.WriteLine(CheckIfPriceEligable());
                break;
            default:
                Console.WriteLine("Bele secim yoxdur. Yeniden cehd edin");
                break;
        }
    }


    public static string CheckIfBrandExists()
    {
        {
            Console.WriteLine("Yoxlamaq istediyiniz avtomobilin brendini qeyd edin:");
            string userBrand = Console.ReadLine();
            foreach (string carBrand in carBrands)
            {
                if (carBrand == userBrand)
                {
                    return $"Bu brendde avtomibil var!";
                }

            }
            return $"Burada {userBrand} adli avtomobil yoxdur!";
        }

    }
    public static void CreateNewCar()
    {
        Car car = new Car();
        Console.WriteLine("Avtomobilin brendini yazin:");
        car.brand = Console.ReadLine();
        Console.WriteLine("Avtomobilin modelini yazin:");
        car.model = Console.ReadLine();
        Console.WriteLine("Avtomobilin rengini yazin:");
        car.color = Console.ReadLine();
        Console.WriteLine("Avtomobilin qiymetini yazin:");
        car.price = Convert.ToInt32(Console.ReadLine());
        car.PrintInfo();
    }
    public static string CheckIfPriceEligable()
    {
        Console.WriteLine("Avtomobilin qiymetini yazin:");
        int carPrice = Convert.ToInt32(Console.ReadLine());
        if (carPrice <= 25000 || carPrice > 150000)
        {
            return "Bu avtomobil uygun deyil!";
        }
        else
        {
            return "Avtomobil uygundur!";
        }

    }
}
