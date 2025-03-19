using Application.Contracts;
using Domain.Entities.ProductEntity;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.ProductBrands.Queries.GetAll
{
    public class GetAllBrandQueryHandler : IRequestHandler<GetAllBrandQuery, IEnumerable<ProductBrand>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetAllBrandQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public async Task<IEnumerable<ProductBrand>> Handle(GetAllBrandQuery request, CancellationToken cancellationToken)
        {
            var spec = new ProductBrandSpec();
            var Result = await _unitOfWork.Repository<ProductBrand>().ListAsyncSpec(spec, cancellationToken);
            return Result;
            //return await _unitOfWork.Repository<ProductBrand>().GetAllAsync(cancellationToken);
        }
    }
}
