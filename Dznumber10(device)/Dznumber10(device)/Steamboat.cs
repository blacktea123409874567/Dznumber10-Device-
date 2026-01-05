using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dznumber10_device_
{
    public class Steamboat:Device
    {
        public Steamboat(string name, string characteristics) : base(name, characteristics) { }
        public Steamboat() : this("steamboat", "Can float") { }
        public override void Sound()
        {
            Console.WriteLine("Brrum Brrrrrum");
        }
    }
}
