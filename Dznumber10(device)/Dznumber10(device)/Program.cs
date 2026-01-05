namespace Dznumber10_device_
{
    class Program
    {
        static void Main(string[] args)
        {
            Device[] devices = new Device[]
            {
                new Kettle(),
                new Microwave("LG NeoChef", "1000W, Black"),
                new Car(),
                new Steamboat("Steam", "ship, 200,000 tons")
            };

            RunMetods(devices);
        }

        static void RunMetods(Device[] devices)
        {
            foreach (Device device in devices)
            {
                device.Show();
                device.Desc();
                device.Sound();
                Console.WriteLine();
                Console.WriteLine();
                
            }
        }

    }
}