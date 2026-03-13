using System;
using System.Collections.Generic;
using System.Reflection.Emit;
using System.Text;

namespace ConsoleAppDvT.InyeccionDependencias
{
    public class ProductManagment
    {
        private readonly ILabelServices _labelServices;

        public ProductManagment(ILabelServices labelServices)
        {
            this._labelServices = labelServices;
        }

        public void PrintLabel(Product product)
        {
            var label = _labelServices.GenerateLabel(product);
            Console.WriteLine(label);
        }
    }
}
