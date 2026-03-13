// See https://aka.ms/new-console-template for more information
using ConsoleAppDvT;
using ConsoleAppDvT.Asincronos;
using ConsoleAppDvT.InyeccionDependencias;
using ConsoleAppDvT.PAtronAdaptador;

Console.WriteLine("Hello, World!");


var product = new Product("Mouse Gamer",300);

var productDTO = ProductAdapter.ToDto(product);
Console.WriteLine($"{productDTO.Name}-{productDTO.Price:C} - Code:{productDTO.Code}");

//inyeccion
ILabelServices labelServices = new LabelService();
var manager = new ProductManagment(labelServices);

var monitor = new Product("Monitor", 100);
var installacion = new ServiceProduct("Isntalacion Monitor", 20, 30);

manager.PrintLabel(monitor);
manager.PrintLabel(installacion);

var firstProduct = await new ProducRepository().GetProduct(1);
firstProduct.Description = "Esta es la descripcion del primer propducto"; 
Console.WriteLine($"{firstProduct.Name} - Price:{firstProduct.Price:C}-{firstProduct.Description}");