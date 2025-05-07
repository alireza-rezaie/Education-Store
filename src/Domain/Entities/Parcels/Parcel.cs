using Domain.Entities.Base;
using Domain.Entities.Identity;
using Domain.Entities.Order;
using Domain.Entities.ProductEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities.Parcels
{
    public class Parcel : BaseAudiTableEntity, ICommands
    {
        public string Uniquecode { get; set; }
        public int StateSourceCode { get; set; }
        public int CitySourceCode { get; set; }
        //public int SourceCode { get; set; }

        public int StateDestCode { get; set; }
        public int CityDestCode { get; set; }
        public int DestCode { get; set; }

        public int BoxSize { get; set; }
        public int ParcelPrice { get; set; }


        public decimal TotalPrice { get; set; }
        public decimal PostPrice { get; set; }
        public decimal PostFare { get; set; }
        public decimal InsurancePrice { get; set; }
        public decimal Tax { get; set; }

        public decimal SendplacePrice { get; set; }
        public decimal SmsPrice { get; set; }
        public decimal NonstandardPrice { get; set; }
        public decimal BoxPrice { get; set; }
        public int SeviceType { get; set; }
        public int ParcelContent { get; set; }


        public Sender Senders { get; set; }
        public Receiver Receivers { get; set; }

        public string PictureUrl { get; set; }

        public string Description { get; set; }
        public bool IsActive { get; set; } = true;
        public bool IsDelete { get; set; } = false;
        public string Summary { get; set; }
        public User User { get; set; }


    }
}
