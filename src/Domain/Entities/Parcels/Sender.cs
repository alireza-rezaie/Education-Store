using Domain.Entities.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities.Parcels
{
    public class Sender 
    {
        public string SenderFirstName { get; set; }
        public string SenderLastName { get; set; }
        public string SenderMobileNumber { get; set; }

        public string SenderNationalCode { get; set; }
        public string SenderAddress { get; set; }
        public string SenderPostalCode { get; set; }
        public string SenderHouseNumber { get; set; }
        public string SenderHomeUnit { get; set; }

    }
}
