using Domain.Entities.Base;
using Domain.Entities.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities.ProductEntity
{
    public class ProductBrand : BaseAudiTableEntity, ICommands
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public bool IsActive { get; set; }
        //public bool IsDelete { get; set; }
        public string Summary { get; set; }

        public User user { get; set; }

    }
}
