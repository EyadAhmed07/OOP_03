
//using OOP_3.Classes;
using OOP_3.Struct;
using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_3.Classes.Inheritance
{
    internal class StandardShipment:Shipment
    {
        public StandardShipment(string trackingcode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination) 
            :base(trackingcode, description, weight, deliveryFee, destination)
        {

        }

        public override void PrintShipment()
        {
            Console.WriteLine("     *Standard Shipment*");
            Console.WriteLine($"Tracking Code    : {TrackingCode}");
            Console.WriteLine($"Description      : {Description}");
            Console.WriteLine($"Weight           : {Weight}");
            Console.WriteLine($"Delivery Fee     : {DeliveryFee}");
            //Console.WriteLine($"Destination: {Destination.GetFullAddress()}");
            Console.WriteLine($"Estimated Cost   : {EstimatedCost}");
        }
    }
}
