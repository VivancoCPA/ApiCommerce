using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleAppDvT.InyeccionDependencias
{
    public class LabelService : ILabelServices
    {
        public string GenerateLabel(Product product)
        {
            return $"{product.Name}-{product.Price:C}- Code_ {product.GetType().Name}-{product.GetHashCode()}";
        }
    }
}
