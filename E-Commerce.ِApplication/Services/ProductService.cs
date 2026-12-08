using AutoMapper;
using E_Commerce._ِApplication.Common;
using E_Commerce._ِApplication.DTOS.Products;
using E_Commerce._ِApplication.Specifications;
using E_Commerce.Application.Contracts;
using E_Commerce.Domain.Contracts;
using E_Commerce.Domain.Entities.Products;

namespace E_Commerce.Application.Services
{
    public class ProductService(IUnitOfWork unitOfWork,IMapper mapper) : IProductService
    {
        public async Task<Result<PaginatedResult<ProductDto>>> GetAllProductsAsync(ProductQueryParams queryParams, CancellationToken ct = default)
        {
            var Spec = new ProductWithBrandAndTypeSpecifications(queryParams);
            var products = await unitOfWork.GetRepository<Product, int>().GetAllAsync(Spec, ct,p => p.ProductBrand,p => p.ProductType);
            var data = mapper.Map<IReadOnlyList<ProductDto>>(products);
            var countSpec = new ProductCountSpecifications(queryParams);

            var countOfAllProducts = await unitOfWork
                .GetRepository<Product, int>()
                .CountAsync(countSpec);

            var result = new PaginatedResult<ProductDto>(
                queryParams.PageIndex,
                queryParams.PageSize,
                countOfAllProducts,
                data);

            return Result<PaginatedResult<ProductDto>>.Ok(result);
        }

        public async Task<Result<ProductDto>> GetProductAsync(int id,CancellationToken ct = default)
        {
            var Spec = new ProductWithBrandAndTypeSpecifications(id);
            var product = await unitOfWork.GetRepository<Product, int>() .GetByIdAsync(Spec, ct,p => p.ProductBrand,p => p.ProductType);

            if (product is null)
            {
                return Result<ProductDto>.Fail(Error.NotFound("Product.NotFound",$"Product with ID {id} was not found."));
            }

            var data = mapper.Map<ProductDto>(product);

            return Result<ProductDto>.Ok(data);
        }

        public async Task<Result<IReadOnlyList<BrandDto>>> GetAllBrandsAsync(CancellationToken ct = default)
        {
            var brands = await unitOfWork.GetRepository<ProductBrand, int>().GetAllAsync(ct);

            var data = mapper.Map<IReadOnlyList<BrandDto>>(brands);

            return Result<IReadOnlyList<BrandDto>>.Ok(data);
        }

        public async Task<Result<IReadOnlyList<TypeDto>>> GetAllTypesAsync(CancellationToken ct = default)
        {
            var types = await unitOfWork.GetRepository<ProductType, int>().GetAllAsync(ct);

            var data = mapper.Map<IReadOnlyList<TypeDto>>(types);

            return Result<IReadOnlyList<TypeDto>>.Ok(data);
        }
    }
}
