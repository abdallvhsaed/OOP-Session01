using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_Session01
{
    internal struct DeliveryCenter
    {
        private const int MaxCapacity = 10;
        private Shipment[] shipments;
        private int count;

        public DeliveryCenter()
        {
            shipments = new Shipment[MaxCapacity];
            count = 0;
        }

        private void EnsureInitialized()
        {
            if (shipments == null)
            {
                shipments = new Shipment[MaxCapacity];
                count = 0;
            }
        }

        // Integer indexer
        public Shipment this[int index]
        {
            get
            {
                EnsureInitialized();
                if (index >= 0 && index < count)
                {
                    return shipments[index];
                }
                return default;
            }
            set
            {
                EnsureInitialized();
                if (index >= 0 && index < count)
                {
                    shipments[index] = value;
                }
            }
        }

        // String indexer (searches by TrackingCode)
        public Shipment this[string trackingCode]
        {
            get
            {
                EnsureInitialized();
                if (string.IsNullOrWhiteSpace(trackingCode))
                {
                    return default;
                }

                string target = trackingCode.Trim();
                for (int i = 0; i < count; i++)
                {
                    if (!string.IsNullOrEmpty(shipments[i].TrackingCode) &&
                        string.Equals(shipments[i].TrackingCode, target, StringComparison.OrdinalIgnoreCase))
                    {
                        return shipments[i];
                    }
                }
                return default;
            }
        }

        public int Count
        {
            get
            {
                EnsureInitialized();
                return count;
            }
        }

        public bool AddShipment(Shipment shipment)
        {
            EnsureInitialized();
            if (count >= MaxCapacity)
            {
                return false;
            }

            shipments[count] = shipment;
            count++;
            return true;
        }
    }
}
