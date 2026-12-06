using OOP_3.Classes;
using OOP_3.Classes.Inheritance;
using OOP_3.Struct;

namespace OOP_3
{
    internal class Program
    {

        #region Question01
        /*
         
         a) _Method Overloading -> Allows methods with the same name but different Parameters .
           _Method Overriding -> Allows subclass to havea specific implementation of a method that
              is already defined in its parent class.

         b) _Static Binding -> Is calling based on Reference type and it resolved at compile time.
            _Dynamic Binding -> Is calling based on Object type and resolved at Run time.
         
         */

        #endregion

        #region Question02
        /*
         
          a) That it prevent inheritance from this class
         
          b) Sealed class  -> Is a class that cannot be inherited by any other class
             Sealed Method -> prevent any overriding on this method.

          c) No, Beacuse method behaviour is locked to prevent any further subclasses from changing it.
         
         */


        #endregion



        static void Main(string[] args)
        {

            Driver driver1 = new Driver();

            DeliveryCenter deliveryCenter = new DeliveryCenter();

            deliveryCenter.driver = driver1;

            Console.WriteLine("==========================================");
            while (true)
            {
                Console.Write("Enter Delivery Center Name: ");
                deliveryCenter.CenterName = Console.ReadLine()!;
                if (!string.IsNullOrEmpty(deliveryCenter.CenterName))
                    break;

            }
            Console.WriteLine("==========================================");

            while (true)
            {
                Console.Write("Driver Name: ");
                deliveryCenter.driver.FullName = Console.ReadLine()!;
                if (!string.IsNullOrEmpty(deliveryCenter.driver.FullName))
                    break;
            }
            Console.WriteLine("--------------------------------------------");




            string[] ShipmentTypes = { "Standard Shipment", "Express Shipment", "International Shipment" };


            StandardShipment? standard=null;




            for (int i = 0; i < 3; i++)
            {

                Console.WriteLine($"\n--- {ShipmentTypes[i]} ---\n");

                string trackCode;
                while (true)
                {
                    Console.Write("Tracking Code: ");
                    trackCode = Console.ReadLine()!;
                    if (!string.IsNullOrWhiteSpace(trackCode))
                        break;
                    Console.WriteLine("Invalid Tracking Code !");
                }

                string description;
                while (true)
                {
                    Console.Write("Description: ");
                    description = Console.ReadLine()!;
                    if (!string.IsNullOrWhiteSpace(description))
                        break;
                    Console.WriteLine("Invalid Description");
                }

                decimal weight;
                while (true)
                {
                    Console.Write("Weight: ");
                    if (decimal.TryParse(Console.ReadLine(), out weight) && weight > 0)
                        break;
                    Console.WriteLine("Invalid Weight");
                }

                decimal deliveryFee;
                while (true)
                {
                    Console.Write("Delivery Fee: ");
                    if (decimal.TryParse(Console.ReadLine(), out deliveryFee) && deliveryFee > 0)
                        break;
                    Console.WriteLine("Invalid DeliveryFee");
                }

                DeliveryAddress deliveryAddress = new DeliveryAddress();

                if (i == 0)
                {
                    standard = new StandardShipment(trackCode, description, weight, deliveryFee, deliveryAddress);
                    deliveryCenter.AddShipment(standard);
                    Console.WriteLine("-----------------------------------------------------");
                }
                else if (i == 1)
                {
                    decimal extraFee;
                    while (true)
                    {
                        Console.Write("Extra Fee: ");
                        if (decimal.TryParse(Console.ReadLine(), out extraFee) && extraFee > 0)
                            break;
                        Console.WriteLine("Invalid ExtraFee");
                    }

                    ExpressShipment expressShipment = new ExpressShipment(trackCode, description, weight, deliveryFee, deliveryAddress, extraFee);
                    deliveryCenter.AddShipment(expressShipment);
                    Console.WriteLine("-----------------------------------------------------");
                }
                else
                {
                    string destinationCountry;
                    while (true)
                    {
                        Console.Write("Destination Country: ");
                        destinationCountry = Console.ReadLine()!;
                        if (!string.IsNullOrWhiteSpace(destinationCountry))
                            break;
                        Console.WriteLine("Invalid Destination Country");
                    }

                    decimal customFee;
                    while (true)
                    {
                        Console.Write("Custom Fee: ");
                        if (decimal.TryParse(Console.ReadLine(), out customFee) && customFee > 0)
                            break;
                        Console.WriteLine("Invalid CustomFee");
                    }

                    InternationalShipment international = new InternationalShipment(trackCode, description, weight, deliveryFee, deliveryAddress, destinationCountry,
                        customFee);
                    deliveryCenter.AddShipment(international);
                    Console.WriteLine("========================================================");
                }
            }

            #region Print All Shipments

            Console.WriteLine("\t __All Shipments__");
            deliveryCenter.PrintAllShipments();

            #endregion


            #region Call DeliveryHelper

            for (int i = 0; i < 3; i++)
            {
                DeliveryHelper.PrintShipmentDetails(deliveryCenter[i]);
                if(i<2)
                Console.WriteLine("\t---------------------");
            }

            Console.WriteLine("===========================================\n");

            #endregion


            #region Update Weight
            Console.WriteLine("  *Updating Weight for Standard Shipment*  \n");
            decimal originWeight;
            decimal NewWeight;
            while (true)
            {
                Console.Write("Enter original Weight: ");
                bool isWeight = decimal.TryParse(Console.ReadLine(), out originWeight);
                if (standard?.Weight == originWeight && isWeight && originWeight > 0)
                    break;
                else
                    Console.WriteLine("Invalid Weight or Not Equal original weight!");
            }
            while (true)
            {
                Console.Write("Enter New Weight: ");
                bool isWeight = decimal.TryParse(Console.ReadLine(), out NewWeight);
                if (isWeight && NewWeight > 0)
                    break;
                else
                    Console.WriteLine("Invalid Weight!");
            }

            standard.updateWeight(NewWeight);
            standard.updateWeight(NewWeight, 2);

            #endregion


            Console.WriteLine("\n=============================================");


            #region Build a Shipment[]
            Shipment[] shipments =
               {
                new StandardShipment("SH-101","Watch",2,120, new DeliveryAddress()),
                new ExpressShipment("SH-105","Laptop",5,200, new DeliveryAddress(),100),
                new InternationalShipment("GH-208","Camera",1,150, new DeliveryAddress(),"Egypt",90),

            };

            foreach (Shipment shipment in shipments)
            {
                DeliveryHelper.PrintShipmentDetails(shipment);
                Console.WriteLine("\t===================");
            }
            #endregion


            
            /*
              l.) 

               _Sealed Class: class that cannot be inherited by any other class

               _Sealed Method -> prevent any overriding on this method.
             
             */

        }
    } 
}
