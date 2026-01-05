namespace Dznumber10_device_
{
    public class Kettle:Device
    {
        public Kettle(string name, string characteristics) : base(name, characteristics) { }
        public Kettle() : this("Kettle", "can bouling water") { }
        public override void Sound()
        {
            Console.WriteLine("piiip piip  Brrrr Brrrrr ... bool bool bool ...");
        }
    }
}
