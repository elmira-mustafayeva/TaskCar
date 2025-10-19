using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppCar
{
    public class Car
    { 
        public Car() { }    
        
            public string brand;
            public string model;
            public string color;
            public int price;
            public void PrintInfo()
        {
            Console.WriteLine($"Brend: {brand}, Model: {model}, Color: {color}, Price: {price}");
        }

        public void CheckPrice(int userPrice)
        {
            if (price < 25000 || price > 150000)
            {
                Console.WriteLine(" Bu avtomobili elave ede bilmezsiniz");
            }
            else  price = userPrice;
        }

    }
}
