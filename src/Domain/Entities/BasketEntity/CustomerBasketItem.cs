using Domain.Entities.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities.BasketEntity
{
    public class CustomerBasketItem : BaseEntity
    {
        public string Product { get; set; }
        public string Type { get; set; }
        public string Brand { get; set; }
        public int Quantity { get; set; }
        public decimal BrandId { get; set; }
        public decimal DisCount { get; set; }
        public string PictureUrl { get; set; }

    }
}
