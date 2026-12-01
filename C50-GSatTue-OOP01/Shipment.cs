using System;
using System.Collections.Generic;
using System.Text;

namespace C50_GSatTue_OOP01
{
    internal struct Shipment
    {
        string TrackingCode;
        string Description;
        double Weight;
        decimal DeliveryFee;
       
        public DeliveryAddress Destination { get; set; }
        
        public string _TrackingCode
        {
            get
            {
                return TrackingCode;
            }
            private set
            {
                if (!(string.IsNullOrWhiteSpace(value) || string.IsNullOrEmpty(value)))
                {
                    TrackingCode = value;
                }

            }
        }
        public string _Description
        {
            get
            {
                return Description;
            }
            set
            {
                if (!(string.IsNullOrWhiteSpace(value) || string.IsNullOrEmpty(value)))
                {
                    Description = value;
                }

            }
        }
        public double _Weight
        {
            get
            {
                return Weight;
            }
            set
            {
                if (value > 0)
                {
                    Weight = value;
                }
                
            }

        }
        public decimal _DeliveryFee
        {
            get
            {
                return DeliveryFee;
            }
           private set
            {
                if (value > 0)
                {
                    DeliveryFee = value;
                }
                
            }
        }
        public double EstimatedCost
        {
            get
            {
                return (double)DeliveryFee + (Weight * 5) ;
            }
        }
        // Q2
        public Shipment(string trackingCode)
        {
            TrackingCode = trackingCode;
            Description = "Unknown";
            Weight = 1;
            DeliveryFee = 50;
            Destination = new DeliveryAddress();
        }
        public Shipment(string trackingCode ,string description , double weight , decimal deliveryFee , DeliveryAddress destination)
        {
            TrackingCode = trackingCode;
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
            Destination = destination;
        }
        //Q3
        public void UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0) DeliveryFee = newFee;
        }
        public void PrintShipment()
        {
            Console.WriteLine(TrackingCode + " "+Description +" "+Weight+" "+DeliveryFee+" "+Destination+" "+ EstimatedCost);
        }
    }

}
