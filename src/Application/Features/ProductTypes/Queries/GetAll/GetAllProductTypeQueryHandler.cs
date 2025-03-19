using Application.Contracts;
using Domain.Entities.ProductEntity;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.ProductTypes.Queries.GetAll
{
    public class GetAllProductTypeQueryHandler : IRequestHandler<GetAllProductTypeQuery, IEnumerable<ProductType>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetAllProductTypeQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<ProductType>> Handle(GetAllProductTypeQuery request, CancellationToken cancellationToken)
        {
            return await _unitOfWork.Repository<ProductType>().GetAllAsync(cancellationToken);
        }
    }
}
