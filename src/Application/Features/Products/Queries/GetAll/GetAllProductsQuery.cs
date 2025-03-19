using Application.Contracts;
using Application.Dtos.Products;
using Application.Wrappers;
using Domain.Entities;
using MediatR;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Products.Queries.GetAll
{
    public class GetAllProductsQuery : RequestParemetersBasic, IRequest<PaginationResponse<ProductDto>> , ICacheQuery  
    {
        //public int page { get; set; }
        public int? BrandId { get; set; }
        public int? TypeID { get; set; }
        [NotMapped]
        public int HoursSaveData => 1;
    }
}
