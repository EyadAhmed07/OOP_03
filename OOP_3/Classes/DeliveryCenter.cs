using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_3.Classes
{
    internal class DeliveryCenter
    {
        private Shipment[] shipment=new Shipment[20];
        private string centerName;


 
        public Driver driver {  get; set; }
        public string CenterName {
            get { return centerName; }
            set
            {
                if(!string.IsNullOrEmpty(value))
                    centerName= value;
                else
                    Console.WriteLine("Invalid  Delivery Center Name!");
            }
        }


        #region indexers
        public Shipment this[int index]
        {
            get
            {
                if (index < shipment.Length && index >= 0)
                    return shipment[index];
                else
                    return default;

            }
            set
            {
                if (index < shipment.Length && index >= 0)
                    shipment[index] = value;
            }
        }


        public Shipment this[string trackingCode]
        {

            get
            {
                if (!string.IsNullOrWhiteSpace(trackingCode))
                {
                    for (int i = 0; i < shipment.Length; i++)
                    {
                        if (shipment[i] != null&&shipment[i].TrackingCode == trackingCode)
                            return shipment[i];
                    }
                }
                else
                {
                    return default;
                }

                return default;
            }
        }
        #endregion


        #region  Methods
        int index = 0;
        public bool AddShipment(Shipment shipments)
        {

            if (index >= shipment.Length)
                return false;

            shipment[index] = shipments;
            index++;
            return true;
        }

        public bool RemoveShipment(string trackingCode)
        {
            for (int i = 0; i < shipment.Length; i++)
            {
                if (shipment[i] !=null && shipment[i].TrackingCode == trackingCode)
                {
                    shipment[i] = null;
                    Console.WriteLine("Shipment Removed successfully");
                    return true;
                }
            }
            return false;
        }

        public void PrintAllShipments()
        {
            for(int i = 0;i < shipment.Length;i++)
                if (shipment[i] != null)
                    shipment[i].PrintShipment();
            Console.WriteLine("_______________________________________________________\n");
        }


        #endregion
    }
}
