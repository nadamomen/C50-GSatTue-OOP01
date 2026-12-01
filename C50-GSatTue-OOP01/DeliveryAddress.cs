using System;
using System.Collections.Generic;
using System.Text;

namespace C50_GSatTue_OOP01
{
    internal struct DeliveryAddress
    {
       public string City, Street;
       public int BuildingNumber;
        public DeliveryAddress(string City , string Street , int BuildingNumber)
        {
            this.City = City;
            this.Street = Street;
            this.BuildingNumber = BuildingNumber;
        }
        public string GetFullAddress()
        {
            return City + " " + Street + " " + BuildingNumber;
        }

    }
}
