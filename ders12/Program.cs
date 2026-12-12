namespace ders12
{
    public delegate void Notify(string message);

    public class AlarmSystem
    {
        public event Notify? AlarmStarted;

        public void StartAlarm(string message)
        {

            AlarmStarted?.Invoke(message);
        }
    }
    class Xidmet
    {
        public Xidmet(string? name)
        {
            Name = name;
        }


        public string? Name { get; set; }
        public bool Cagirmaq { get; set; } = false;
        public void StartAlarm(string message)
        {
            Console.WriteLine($"{Name}: {message}");
        }

        static void ToggleSubcribe(Xidmet platform, AlarmSystem notify)
        {
            if (platform.Cagirmaq) //eger abonedirse,abonelikden cixaracaq
            {
                platform.Cagirmaq = false;
                notify.AlarmStarted -= platform.StartAlarm; //abonelikden cixardi
                Console.WriteLine($"{platform.Name} unsubscribbed...");
            }
            else
            {
                platform.Cagirmaq = true;
                notify.AlarmStarted += platform.StartAlarm; //abone edirik
                Console.WriteLine($"{platform.Name} subscribed...");
            }
        }


        internal class Program
        {
            static void Main(string[] args)
            {
                var sms_service = new Xidmet("Sms System");
                var security_service = new Xidmet("Security Service");
                var fire_department = new Xidmet("Fire Department");

                AlarmSystem alarm = new AlarmSystem();

                while (true)
                {
                    Console.Write("1. Sms System \n2. Security Service  \n3. Fire Department  \n0.Send Message \nChoose: ");

                    var choice = Console.ReadLine();
                    Console.Clear();

                    switch (choice)
                    {
                        case "1":
                            ToggleSubcribe(sms_service, alarm);
                            break;
                        case "2":
                            ToggleSubcribe(security_service, alarm);
                            break;
                        case "3":
                            ToggleSubcribe(fire_department, alarm);
                            break;
                        case "0":
                            alarm.StartAlarm("You have new message..."); //eveti invoke edirik
                            break;
                        default:
                            Console.WriteLine("Wrong input....");
                            break;
                    }

                }
            }
        }
    }
}
