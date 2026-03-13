using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleAppDvT.PAtronAdaptador
{
    public class ProductAdapter
    {
        public static ProductDTO ToDto(Product product)
        {
            return new ProductDTO
            {
                Name = product.Name ?? "No Name",
                Price = product.Price,
                Code = $"P-{product.Id}-{product.UniqueCode.ToString().Substring(0,8)}"
            };
        }
    }
}
