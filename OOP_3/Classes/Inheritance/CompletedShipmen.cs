using OOP_3.Struct;
using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_3.Classes.Inheritance
{
    internal sealed class CompletedShipmen:Shipment
    {
        public CompletedShipmen(string trackingcode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination)
            : base(trackingcode, description, weight, deliveryFee, destination)
        {

        }
    }
}
