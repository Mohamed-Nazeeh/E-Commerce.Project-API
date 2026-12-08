using E_Commerce._ِApplication.Common;
using E_Commerce.Domain.Entities.Products;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce._ِApplication.Specifications
{
    public class ProductWithBrandAndTypeSpecifications : BaseSpecifications<Product, int>
    {
        // Get All
        public ProductWithBrandAndTypeSpecifications(ProductQueryParams queryParams) : base
            (P => (!queryParams.BrandId.HasValue || P.BrandId == queryParams.BrandId.Value) && (!queryParams.TypeId.HasValue || P.TypeId == queryParams.TypeId.Value)
            && (string.IsNullOrEmpty(queryParams.SearchValue) || P.Name.ToLower().Contains(queryParams.SearchValue)))
        {
            AddInclude(P => P.ProductBrand);
            AddInclude(P => P.ProductType);
            switch (queryParams.Sort)
            {
                case ProductSort.NameAsc:
                    AddOrderBy(P => P.Name);
                    break;

                case ProductSort.NameDesc:
                    AddOrderBy(P => P.Name);
                    break;

                case ProductSort.PriceAsc:
                    AddOrderBy(P => P.Price);
                    break;

                case ProductSort.PriceDesc:
                    AddOrderDescBy(P => P.Price);
                    break;

                default:
                    AddOrderBy(P => P.Id);
                    break;
            }
            ApplyPagination(queryParams.PageSize, queryParams.PageIndex);
        }
        public ProductWithBrandAndTypeSpecifications(int id) : base(x => x.Id == id)
        {
            AddInclude(P => P.ProductBrand);
            AddInclude(P => P.ProductType);
        }
    }
}
