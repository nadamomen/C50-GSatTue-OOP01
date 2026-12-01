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

            #region Q2 // lessaa
            // a) Identify at least three problems with this design from an encapsulation perspective.
            // the customer can change destination , the Weight and the Deliveryfee  
            // b) How can private fields and public properties improve this design?
            // by making the properties read-only by the customer and private fields customer can't get to it
            #endregion


            //Part 02 : Practical //
            #region Q1
            //DeliveryAddress deliveryAddress = new DeliveryAddress("city", "street", 2); ;
            //DeliveryAddress deliveryAddress2 = deliveryAddress;
            //deliveryAddress2.City = "city2";
            //Console.WriteLine(deliveryAddress.City );
            //Console.WriteLine(deliveryAddress2.City );
            #endregion

            DeliveryCenter deliveryCenter = new DeliveryCenter() ;
            for(int i = 0; i < 3; i++)
            {
                Shipment shipment = new Shipment();
                Console.WriteLine($"Enter Shipment  {i} Data");
                String a;
                while (true)
                {
                    a = Console.ReadLine();
                    if (string.IsNullOrEmpty(a)) continue;
                    break;
                }
                Console.WriteLine("enter tracking code");


                   
                

            }




        }
    }
}
