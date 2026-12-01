namespace C50_GSatTue_OOP01
{
    internal class Program
    {
        static void Main(string[] args)
        {

            // Part 01 : Theoretical Questions //

            #region Q1
            //a) What happens when a DeliveryAddress variable is copied into another variable and the copy is modified?
            // no change will happen to the original variable becuz it's copy by value
            //b) What happens when a Customer variable is copied into another variable and one variable modifies the object
            // the change will affect both of them cuz it's copy by reference
            #endregion

            #region Q2 
            // a) Identify at least three problems with this design from an encapsulation perspective.
            // the customer can change destination , the Weight and the Deliveryfee to what ever he likes and that's not right 
            // no security , maybe he added not valid data , no rules and i can't change how data is stored in the future
            // b) How can private fields and public properties improve this design?
            //   no change can happen unless i let the set as public and when the value validate the rules more secure i can make the set private if i don't wan't the customer to chane it
            //   and it's eaiser to change in the future without affect things outside the class 
            #endregion

            //Part 02 : Practical //
            #region Q1
            //DeliveryAddress deliveryAddress = new DeliveryAddress("city", "street", 2); ;
            //DeliveryAddress deliveryAddress2 = deliveryAddress;
            //deliveryAddress2.City = "city2";
            //Console.WriteLine(deliveryAddress.City);
            //Console.WriteLine(deliveryAddress2.City);
            #endregion

            // Q6

            DeliveryCenter deliveryCenter = new DeliveryCenter();
            for (int i = 0; i < 3; i++)
            {
                Shipment shipment = new Shipment("SHI" + (i + 1));
                Console.WriteLine($"Enter Shipment {i + 1} Data:\n");

                String Description;
                while (true)
                {
                    Console.Write("Description: ");
                    Description = Console.ReadLine();
                    if (string.IsNullOrEmpty(Description)) continue;
                    break;
                }
                shipment._Description = Description;
                double Weight;
                while (true)
                {
                    Console.Write("Weight: ");
                    bool b = double.TryParse(Console.ReadLine(), out Weight);
                    if (!b) continue;
                    break;
                }
                shipment._Weight = Weight;
                decimal Deliveryfees;
                while (true)
                {
                    Console.Write("Deliveryfees: ");
                    bool b = decimal.TryParse(Console.ReadLine(), out Deliveryfees);
                    if (!b) continue;
                    break;
                }
                shipment.UpdateDeliveryFee(Deliveryfees);
                DeliveryAddress deliveryaddress = new DeliveryAddress();
                string City;
                while (true)
                {
                    Console.Write("City: ");
                    City = Console.ReadLine();
                    if (string.IsNullOrEmpty(City)) continue;
                    break;
                }
                deliveryaddress.City = City;

                string street;
                while (true)
                {
                    Console.Write("Street: ");
                    street = Console.ReadLine();
                    if (string.IsNullOrEmpty(street)) continue;
                    break;
                }
                deliveryaddress.Street = street;

                int Buildingno;
                while (true)
                {
                    Console.Write("Building Number: ");
                    bool b = int.TryParse(Console.ReadLine(), out Buildingno);
                    if (!b) continue;
                    break;
                }
                deliveryaddress.BuildingNumber = Buildingno;
                shipment.Destination = deliveryaddress;

                bool g = deliveryCenter.AddShipment(shipment);
                if (g) Console.WriteLine("shipment added successfuly ");
                else Console.WriteLine("the delivery center is full");

            }

            string trackingcode;
            while (true)
            {
                Console.WriteLine("enter tracking code: ");
                trackingcode = Console.ReadLine();
                if (string.IsNullOrEmpty(trackingcode)) continue;
                break;
            }
            //g
            bool found = false;
            for (int i = 0; i < 3; i++)
            {
                if (deliveryCenter.getthetrackcode(i) == trackingcode)
                {
                    Console.WriteLine("found");
                    deliveryCenter.print(i);
                    found = true;
                }
            }
            if (!found) Console.WriteLine("not found");
            //h
            DeliveryAddress original = new DeliveryAddress();
            DeliveryAddress copy = original;
            original.BuildingNumber = 2;
            original.City = "cairo";
            original.Street = "tahreer";
            // copy by value change in the copy doesn't affect the original
            Console.WriteLine("original " + original.GetFullAddress()+"\n" + " copy: " + copy.GetFullAddress());

        }
    }
}
