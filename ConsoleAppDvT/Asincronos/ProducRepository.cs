using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleAppDvT.Asincronos
{
    public class ProducRepository
    {
        public async Task<Product> GetProduct (int id) 
        {
            //obyenmer de una BD o API Ext o de un file
            Console.WriteLine("Buscando prod");
            await Task.Delay(2000); //2 segs
            return new Product("Producto simulado",500);
        }
    }
}
