using Application.Features.ProductBrands.Queries.GetAll;
using Application.Features.ProductTypes.Queries.GetAll;
using Domain.Entities.ProductEntity;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Web.Common;

namespace Web.Controllers
{
    public class ProductTypeController : BaseApiController
    {
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ProductType>>> Get(CancellationToken cancellationToken)
        {
            //return Ok(Mediator.Send);
            return Ok(await Mediator.Send(new GetAllProductTypeQuery(), cancellationToken));

        }
    }
}
