using OOP_3.Struct;
using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_3.Classes.Inheritance
{
    internal class InternationalShipment:Shipment
    {
        private string? destinationCountry;
        private decimal customsFee;


        public InternationalShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination,
            string destinationCountry,decimal customsFee):base(trackingCode,description,weight,deliveryFee,destination)
        {
            DestinationCountry = destinationCountry;
            CustomsFee = customsFee;
        }


        public string DestinationCountry
        {
            get { return destinationCountry; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    destinationCountry = value;
                else
                    Console.WriteLine("Invalid Destination");
            }
        }

        public decimal CustomsFee
        {
            get { return customsFee; }
            set
            {
                if (value >= 0)
                    customsFee = value;
                else
                    Console.WriteLine("Invalid CustomsFee");
            }
        }

        public override decimal EstimatedCost => base.EstimatedCost+CustomsFee;


        //Methods
        public virtual void  GenerateCustomsReport()
        {
            Console.WriteLine("In InternationalShipment class ");
        }

        public override void PrintShipment()
        {
            
            Console.WriteLine("     *International Shipment*");
            Console.WriteLine($"Tracking Code       : {TrackingCode}");
            Console.WriteLine($"Description         : {Description}");
            Console.WriteLine($"Weight              : {Weight}");
            //Console.WriteLine($"Destination      : {Destination.GetFullAddress()}");
            Console.WriteLine($"Destination Country : {destinationCountry} ");
            Console.WriteLine($"Delivery Fee        : {DeliveryFee}");
            Console.WriteLine($"Custom Fee          : {customsFee} ");
            Console.WriteLine($"Estimated Cost      : {EstimatedCost}");
        }


    }
}
