using System;
using System.Collections.Generic;
using System.Text;

namespace AssimentOOP2
{
    internal class PriorityInternationalShipment : InternationalShipment
    {
        public PriorityInternationalShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, decimal customsFee, string destinationCountry) : base(trackingCode, description, weight, deliveryFee, destination, customsFee, destinationCountry)
        {
            
        }
        public sealed override void GenerateCustomsReport()
        {

        }
    }
}
