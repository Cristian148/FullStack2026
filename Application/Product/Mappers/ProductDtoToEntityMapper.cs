using Application.Abstractions;
using Application.Product.DTOs;
using Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Product.Mappers
{
    public class ProductDtoToEntityMapper : IMapper<ProductDto, ProductEntity>
    {
        public ProductEntity Map(ProductDto productDTO)
        {
            return productDTO.Id == null ?
                new ProductEntity(productDTO.Name, 
                                  productDTO.Cost,
                                  productDTO.Price,
                                  productDTO.Active,
                                  productDTO.BrandId) 
                                :
                new ProductEntity((int)productDTO.Id,
                                       productDTO.Name, 
                                       productDTO.Cost, 
                                       productDTO.Price, 
                                       productDTO.Active, 
                                       productDTO.BrandId);
        }
        //ProductEntity IMapper<ProductDto, ProductEntity>.Map(ProductDto input)
        //{
        //    throw new NotImplementedException();
        //}
        //public ProductEntity Map(ProductDto input)
        //{
        //    throw new NotImplementedException();
        //}
    }
}
