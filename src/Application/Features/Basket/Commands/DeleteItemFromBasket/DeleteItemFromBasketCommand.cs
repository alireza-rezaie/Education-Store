using Domain.Entities.BasketEntity;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Basket.Commands.DeleteItemFromBasket
{
    public class DeleteItemFromBasketCommand : IRequest<CustomerBasket>
    {
        public string BasketId { get; set; }
        public int ItemId { get; set; }
        public DeleteItemFromBasketCommand(string basketid,int itemid)
        {
            BasketId = basketid;
            ItemId = itemid;
        }
    }
}
