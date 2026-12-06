using OOP_3.Struct;
using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_3.Classes.Inheritance
{
    internal class ExpressShipment:Shipment
    {
        private decimal extraFee;


        public ExpressShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination,decimal extraFee)
            :base(trackingCode, description, weight, deliveryFee, destination)
        {
            ExtraFee= extraFee;
            
        }
        

        public override decimal EstimatedCost => base.EstimatedCost+ExtraFee;

        public decimal ExtraFee {
            get
            {
                return extraFee;
            }

            set
            {
                if(value>=0) 
                    extraFee= value;
                else
                    Console.WriteLine("Invalid ExtraFee");
            } 
        
        }


        public override void PrintShipment()
        {
            
            Console.WriteLine("     *Express Shipment*");
            Console.WriteLine($"Tracking Code   : {TrackingCode}");
            Console.WriteLine($"Description     : {Description}");
            Console.WriteLine($"Weight          : {Weight}");
            //Console.WriteLine($"Destination   : {Destination.GetFullAddress()}");
            Console.WriteLine($"Delivery Fee    : {DeliveryFee}");
            Console.WriteLine($"Extra Fee       : {extraFee}");
            Console.WriteLine($"Estimated Cost  : {EstimatedCost}");
        }
    }
}
