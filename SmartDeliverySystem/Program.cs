using SmartDeliverySystem;

class Program
{
    static void Main(string[] args)
    {


      
        
            DeliveryCenter center = new DeliveryCenter();

            for (int i = 0; i < 3; i++)
            {
                Console.WriteLine("Enter Shipment " + (i + 1));

                Console.Write("Tracking Code: ");
                string code = Console.ReadLine();

                Console.Write("Description: ");
                string desc = Console.ReadLine();

                Console.Write("Weight: ");
                double weight = double.Parse(Console.ReadLine());

                Console.Write("Delivery Fee: ");
                decimal fee = decimal.Parse(Console.ReadLine());

                Console.Write("City: ");
                string city = Console.ReadLine();

                Console.Write("Street: ");
                string street = Console.ReadLine();

                Console.Write("Building Number: ");
                int building = int.Parse(Console.ReadLine());

                DeliveryAddress address =
                    new DeliveryAddress(city, street, building);

                Shipment shipment =
                    new Shipment(code, desc, weight, fee, address);

                center.AddShipment(shipment);
            }

            for (int i = 0; i < 3; i++)
            {
                Console.WriteLine("Shipment " + (i + 1));
                center[i].PrintShipment();
            }

            Console.Write("Enter Tracking Code to Search: ");
            string searchCode = Console.ReadLine();

            Shipment found = center[searchCode];

            if (found.TrackingCode != null)
            {
                found.PrintShipment();
            }
            else
            {
                Console.WriteLine("Shipment not found.");
            }

            DeliveryAddress address1 =
                new DeliveryAddress("Cairo", "Tahrir Street", 15);

            DeliveryAddress address2 = address1;

            address2.City = "Giza";

            Console.WriteLine("Original Address: " +
                address1.GetFullAddress());

            Console.WriteLine("Copied Address: " +
                address2.GetFullAddress());
        

    }
}
