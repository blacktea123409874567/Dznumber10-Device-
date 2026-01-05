using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dznumber10_device_
{
    public class Microwave:Device
    {
        public Microwave(string name, string characteristics) : base(name, characteristics) { }
        public Microwave() : this("microwave(Tesla Model S)", "can turn on") { }
        public override void Sound()
        {
            Console.WriteLine("pip wrrrrrr wrwrrwwrrwrwrwwrrwrwwrwrwrwrwwrw");
        }
    }
}
