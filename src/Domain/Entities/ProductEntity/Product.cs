using Domain.Entities.Base;
using Domain.Entities.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities.ProductEntity
{
    public class Product : BaseAudiTableEntity, ICommands
    {
        public string Title { get; set; }
        public decimal Price { get; set; }
        public string PictureUrl { get; set; }
        //
        public int ProductTypeId { get; set; }
        public int ProductBrandId { get; set; }

        public string Description { get; set; }
        public bool IsActive { get; set; } = true;
        public bool IsDelete { get; set; } = false;
        public string Summary { get; set; }

        public ProductType productType { get; set; }
        public ProductBrand productBrand { get; set; }
        public User user { get; set; }


    }
}
