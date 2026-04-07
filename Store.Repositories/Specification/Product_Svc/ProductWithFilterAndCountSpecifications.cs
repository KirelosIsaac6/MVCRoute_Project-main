using Store.Data.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Store.Repositories.Specification.Product_Svc
{
    public class ProductWithFilterAndCountSpecifications : BaseSpecification<Product>
    {
        public ProductWithFilterAndCountSpecifications(ProductSpecification specs)
            : base(
                  product =>    (!specs.BrandId.HasValue || product.BrandId == specs.BrandId.Value) &&
                                (!specs.TypeId.HasValue || product.TypeId == specs.TypeId.Value) &&
                                (string.IsNullOrEmpty(specs.Search) || product.Name.Trim().ToLower().Contains(specs.Search))

                  )
        {
        }
    }
}
