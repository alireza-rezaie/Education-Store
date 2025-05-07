using Domain.Entities.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities.Parcels
{
    public class Receiver 
    {
        public string ReceiverFirstName { get; set; }
        public string ReceiverLastName { get; set; }
        public string ReceiverMobileNumber { get; set; }

        public string ReceiverNationalCode { get; set; }
        public string ReceiverAddress { get; set; }
        public string ReceiverPostalCode { get; set; }
        public string ReceiverHouseNumber { get; set; }
        public string ReceiverHomeUnit { get; set; }

    }
}
