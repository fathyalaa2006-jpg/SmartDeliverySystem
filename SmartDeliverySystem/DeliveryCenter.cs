using System;
using System.Collections.Generic;
using System.Text;

namespace SmartDeliverySystem
{
    internal struct DeliveryCenter
    {
        private Shipment[] shipments;

         public DeliveryCenter()
            {
                shipments = new Shipment[10];
            }


        public Shipment this[int index]
        {
            get
            {
                if (index >= 0 && index < 10)
                {
                    return shipments[index];
                }

                return default;
            }

            set
            {
                if (index >= 0 && index < 10)
                {
                    shipments[index] = value;
                }
            }
        }

        public Shipment this[string trackingCode]
        {
            get
            {
                for (int i = 0; i < 10; i++)
                {
                    if (shipments[i].TrackingCode == trackingCode)
                    {
                        return shipments[i];
                    }
                }

                return default;
            }
        }

        public bool AddShipment(Shipment shipment)
        {
            for (int i = 0; i < 10; i++)
            {
                if (shipments[i].TrackingCode == null)
                {
                    shipments[i] = shipment;
                    return true;
                }
            }

            return false;
        }



    }
}
