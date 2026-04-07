using AutoMapper;
using Microsoft.EntityFrameworkCore.Metadata.Conventions;
using Store.Data.Entities;
using Store.Repositories.Interfaces;
using Store.Repositories.Specification.Product_Svc;
using Store.Services.Helper;
using Store.Services.Services.ProductService.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Store.Services.Services.ProductService
{
    public class ProductService : IProductService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public ProductService(IUnitOfWork unitOfWork , IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }
        public async Task<IReadOnlyList<BrandTypeDetailsDto>> GetAllBrandsAsync()
        {
            var brands =await _unitOfWork.Repository<ProductBrand, int>().GetAllAsync();
            var mappedBrands = _mapper.Map<IReadOnlyList<BrandTypeDetailsDto>>(brands);
            return mappedBrands;
        }


        public async Task<PaginatedResultDto<ProductDetailsDto>> GetAllProductsAsync(ProductSpecification input)
        {
            var specs = new ProductWithSpecifications(input);
            var specsWithoutPagination = new ProductWithSpecifications(new ProductSpecification
            {
                BrandId = input.BrandId,
                TypeId = input.TypeId,
                Sort = input.Sort,
                PageSize = int.MaxValue,
            });
            var products = await _unitOfWork.Repository<Product , int>().GetAllWithSpecificationAsync(specs);

            //var countSpecs = new ProductWithFilterAndCountSpecifications(input);  
            var Count = await _unitOfWork.Repository<Product , int>().CountWithSpecificationAsync(specsWithoutPagination);

            var mappedProducts = _mapper.Map<IReadOnlyList<ProductDetailsDto>>(products);

            return new PaginatedResultDto<ProductDetailsDto>(
                input.PageIndex,
                input.PageSize,
                Count,
                mappedProducts);
        }

        public async Task<IReadOnlyList<BrandTypeDetailsDto>> GetAllTypesAsync()
        {
            var types = await _unitOfWork.Repository<ProductType , int>().GetAllAsync();
            var mappedTypes = _mapper.Map<IReadOnlyList<BrandTypeDetailsDto>>(types);
            return mappedTypes;
        }

        public async Task<ProductDetailsDto> GetProductByIdAsync(int? id)
        {
            if (id is null)
                throw new Exception("Id is Null");
            var specs = new ProductWithSpecifications(id.Value);

            var product = await _unitOfWork.Repository<Product, int>().GetByIdWithSpecificationAsync(specs);
            if (product is null)
                throw new Exception("The product is not found");

            var mappedProduct = _mapper.Map<ProductDetailsDto>(product);
            return mappedProduct;
        }
    }
}
