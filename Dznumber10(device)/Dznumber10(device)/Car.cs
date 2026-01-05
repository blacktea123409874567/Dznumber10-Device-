using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dznumber10_device_
{
    
    public class Car : Device
    {
        public Car(string name, string characteristics) : base(name, characteristics) { }
        public Car() : this("Car", "Can make Brrr Brrr") { }
        public override void Sound()
        {
            Console.WriteLine("Brrrr Brrrrr");
        }
    }
}
