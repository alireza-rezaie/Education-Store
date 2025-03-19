using Domain.Entities.BasketEntity;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Basket.Commands.UpdateBasket
{
    public class UpdateBasketCommand : IRequest<CustomerBasket>
    {
        public CustomerBasket CustomerBasket;
        public UpdateBasketCommand(CustomerBasket customerBasket)
        {
            CustomerBasket = customerBasket;
        }
    }
}
