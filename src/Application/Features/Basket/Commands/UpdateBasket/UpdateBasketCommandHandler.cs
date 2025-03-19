using Application.Interfaces;
using Domain.Entities.BasketEntity;
using MediatR;
using MediatR.Pipeline;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Basket.Commands.UpdateBasket
{
    public class UpdateBasketCommandHandler : IRequestHandler<UpdateBasketCommand, CustomerBasket>
    {
        private readonly IBasketRepository _basketRepository;
        public UpdateBasketCommandHandler(IBasketRepository basketRepository) 
        {
            _basketRepository = basketRepository;
        }
        public async Task<CustomerBasket> Handle(UpdateBasketCommand request, CancellationToken cancellationToken)
        {
            return await _basketRepository.UpdateBasketAsync(request.CustomerBasket);
        }
    }
}
