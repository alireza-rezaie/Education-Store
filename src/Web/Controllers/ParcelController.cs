using Application.Dtos.OrderDto;
using Application.Dtos.ParcelsDto;
using Application.Features.Orders.Commands.Create;
using Application.Features.Orders.Queries.GetOrderByIdForUser;
using Application.Features.Orders.Queries.GetOrdersForUser;
using Application.Features.Parcels.Commands.Create;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Web.Common;

namespace Web.Controllers
{
    public class ParcelController : BaseApiController
    {
        [HttpPost("CreateParcel")]
        public async Task<ActionResult<ParcelDto>> CreateParcel([FromBody] CreateParcelCommand request,
        CancellationToken cancellationToken)
        {
            return Ok(await Mediator.Send(request, cancellationToken));
        }

        //[HttpGet("GetParcel")]
        //public async Task<ActionResult<List<ParcelDto>>> GetParcelsForUser(CancellationToken cancellationToken)
        //{
        //    return Ok(await Mediator.Send(new GetParcelForUserQuery(), cancellationToken));
        //}

        //[HttpGet("GetParcelByIdForUser/{id:int}")]
        //public async Task<ActionResult<ParcelDto>> GetParcelByIdForUser([FromRoute] int id,
        //CancellationToken cancellationToken)
        //{
        //    return Ok(await Mediator.Send(new GetParcelByIdForUserQuery(id), cancellationToken));
        //}
    }
}
