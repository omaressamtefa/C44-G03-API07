using DomainLibrary.Models.ProductModule;
using Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.Specification
{
    class ProductWithBrandAndTypeSpecification : BaseSpecification<Product, int>
    {
        public ProductWithBrandAndTypeSpecification(ProductQueryParams queryParms)
            : base(P => (!queryParms.brandId.HasValue || P.BrandId == queryParms.brandId)
             && (!queryParms.typeId.HasValue || P.TypeId == queryParms.typeId)
             && string.IsNullOrWhiteSpace(queryParms.SearchValue) || P.Name.ToLower().Contains(queryParms.SearchValue.ToLower()))
        {
            AddInclude(p => p.ProductBrand);
            AddInclude(p => p.ProductType);
            switch (queryParms.sortingOption)
            {
                case ProductSortingOption.NameAsc:
                    AddOrderBy(P => P.Name);
                    break;

                case ProductSortingOption.NameDesc:
                    AddOrderByDescending(P => P.Name);
                    break;

                case ProductSortingOption.PriceAsc:
                    AddOrderBy(P => P.Price);
                    break;

                case ProductSortingOption.PriceDesc:
                    AddOrderByDescending(P => P.Price);
                    break;

                default:
                    break;
            }
        }

        public ProductWithBrandAndTypeSpecification(int id)
            : base(p => p.Id == id)
        {
            AddInclude(p => p.ProductBrand);
            AddInclude(p => p.ProductType);
        }
    }
}
