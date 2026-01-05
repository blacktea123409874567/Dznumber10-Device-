using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dznumber10_device_
{
    public class Device
    {
        protected string _name;
        protected string _character;



        public virtual void Sound() 
        {
            Console.WriteLine("Device Sound");
        }


        public  void Show()
        {
            Console.WriteLine(_name);
        }

        public void Desc()
        {
            Console.WriteLine(_character);
        }


        public Device(string name, string character) 
        {
            if (string.IsNullOrEmpty(name)) throw new ArgumentNullException("name");
            _name = name;
            if (string.IsNullOrEmpty(character)) throw new ArgumentNullException("character");
            _character = character; 
        }

        public Device(ref Device  device) 
        {
            _name = device._name;
            _character = device._character;
        }

        public Device() 
        {
            _name = "Device";
            _character = "none";
        }
    }
}
