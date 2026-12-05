using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_Session01
{
    internal struct Shipment
    {

        private string trackingCode;
        private string description;
        private double weight;
        private decimal deliveryFee;

        public DeliveryAddress Destination { get; set; }

        public string TrackingCode
        {
            get => trackingCode;
            private set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    trackingCode = value.Trim();
                }
            }
        }

        public string Description
        {
            get => description;
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    description = value.Trim();
                }
            }
        }

        public double Weight
        {
            get => weight;
            set
            {
                if (value > 0)
                {
                    weight = value;
                }
            }
        }

        public decimal DeliveryFee
        {
            get => deliveryFee;
            private set
            {
                if (value > 0)
                {
                    deliveryFee = value;
                }
            }
        }

        public decimal EstimatedCost => DeliveryFee + ((decimal)Weight * 5m);

        public Shipment(string trackingCode)
        {
            this.trackingCode = "UNKNOWN-CODE";
            this.description = "Unknown";
            this.weight = 1;
            this.deliveryFee = 50m;
            this.Destination = new DeliveryAddress("Default City", "Default Street", 1);

            TrackingCode = trackingCode;
        }

        
        public Shipment(
            string trackingCode,
            string description,
            double weight,
            decimal deliveryFee,
            DeliveryAddress destination)
        {
            this.trackingCode = "UNKNOWN-CODE";
            this.description = "Unknown";
            this.weight = 1;
            this.deliveryFee = 50m;
            this.Destination = destination;

            TrackingCode = trackingCode;
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
        }

        public void UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0)
            {
                DeliveryFee = newFee;
            }
        }

        public void PrintShipment()
        {
            Console.WriteLine($"Tracking Code: {TrackingCode}");
            Console.WriteLine($"Description: {Description}");
            Console.WriteLine($"Weight: {Weight} KG");
            Console.WriteLine($"Delivery Fee: {DeliveryFee} EGP");
            Console.WriteLine($"Destination: {Destination.GetFullAddress()}");
            Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
        }

    }
}
