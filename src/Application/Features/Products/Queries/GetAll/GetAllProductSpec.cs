using Application.Contracts.Specification;
using Application.Wrappers;
using Domain.Entities.ProductEntity;
using Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Products.Queries.GetAll
{
    public class GetAllProductSpec : BaseSpecification<Product>
    {
        public GetAllProductSpec(GetAllProductsQuery specParams) : base(Expression.ExpressionSpec(specParams))
        {
            //Include
            AddInclude(x=>x.productBrand);
            AddInclude(x => x.productType);
            //Sort
            if (specParams.TypeSort == TypeSort.Desc)
            {
                switch (specParams.Sort)
                {
                    case 1 :
                        AddOrderByDesc(x=>x.Title);
                        break;
                    case 2:
                        AddOrderByDesc(x => x.productType.Title);
                        break;
                    case 3:
                        AddOrderByDesc(x => x.Price);
                        break;
                    default:
                        AddOrderByDesc(x => x.Title);
                        break;
                }
            }
            else
            {
                switch (specParams.Sort)
                {
                    case 1:
                        AddOrderBy(x => x.Title);
                        break;
                    case 2:
                        AddOrderBy(x => x.productType.Title);
                        break;
                    case 3:
                        AddOrderBy(x => x.Price);
                        break;
                    default:
                        AddOrderBy(x => x.Title);
                        break;
                }
            }
            //Pagination
            ApplyPaging(specParams.PageSize * (specParams.PageIndex - 1), specParams.PageSize);
        }
   


        public GetAllProductSpec(int id) : base(x=>x.Id == id)
        {
            AddInclude(x => x.productBrand);
            AddInclude(x => x.productType);
        }
    }

    public class ProductsCountSpec:BaseSpecification<Product>
    {
        public ProductsCountSpec(GetAllProductsQuery specParams) : base(Expression.ExpressionSpec(specParams))
        {
            IsPagingEnabled = false;
        }
    }

    public static class Expression
    {
        public static Expression<Func<Product, bool>> ExpressionSpec(GetAllProductsQuery specParams)
        {
            return x =>
        (string.IsNullOrEmpty(specParams.Search) || x.Title.ToLower().Contains(specParams.Search))
        &&
        (!specParams.BrandId.HasValue || x.ProductBrandId == specParams.BrandId.Value)
        &&
        (!specParams.TypeID.HasValue || x.ProductTypeId == specParams.TypeID.Value);
        }
    }
}
