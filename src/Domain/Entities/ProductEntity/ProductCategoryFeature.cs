using Domain.Entities.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities.ProductEntity
{
    class ProductCategoryFeature : BaseAudiTableEntity, ICommands
    {
        public string Description { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
        public bool IsActive { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
        public string Summary { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
    }
}
