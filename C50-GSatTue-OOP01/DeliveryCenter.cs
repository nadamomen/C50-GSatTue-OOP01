using System;
using System.Collections.Generic;
using System.Text;

namespace C50_GSatTue_OOP01
{
    internal struct DeliveryCenter
    {
        Shipment[] shipments ;
        int freepos = 0;
        public DeliveryCenter()
        {
            shipments = new Shipment[10];
        }
        public bool AddShipment(Shipment newshipment)
        {
            if (freepos == 10) return false;
            shipments[freepos] = newshipment;
            freepos++;
            return true;

        }
        public string getthetrackcode(int i)
        {
            return shipments[i]._TrackingCode;
        }
        public void print(int i)
        {
            shipments[i].PrintShipment();
        }


    }
}
