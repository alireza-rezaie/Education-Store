using Application.Dtos.Products;
using Application.Features.ProductBrands.Queries.GetAll;
using Application.Features.Products.Queries.Get;
using Application.Features.Products.Queries.GetAll;
using Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Threading;
using Web.Common;

namespace Web.Controllers
{
    public class ProductsController : BaseApiController
    { 
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ProductDto>>> Get([FromQuery] GetAllProductsQuery request,CancellationToken cancellationToken)
        {
            //return Ok(Mediator.Send);
            //GetAllProductQuery
            return Ok(await Mediator.Send(request,cancellationToken ));

        }
        [HttpGet("{Id:int}")]
        public async Task<ActionResult<IEnumerable<ProductDto>>> Get([FromRoute] int Id,CancellationToken cancellationToken)
        {
            //return Ok(Mediator.Send);
            return Ok(await Mediator.Send(new GetProductQuery(Id), cancellationToken));

        }

        
             
    }
}



