using Shared;
using Shared.DataTransferObjects.ProductModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceAbstraction
{
    public interface IProductService
    {
        // Get all products
        Task<PaginatedResult<ProductDto>> GetAllProductsAsync(ProductQueryParams queryParms);

        // Get product by id
        Task<ProductDto> GetProductByIdAsync(int id);

        // Get all Brands
        Task<IEnumerable<BrandDto>> GetAllBrandsAsync();

        // Get all Types
        Task<IEnumerable<TypeDto>> GetAllTypesAsync();
    }
}
