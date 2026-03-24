using ApiEcommerce.Constans;
using ApiEcommerce.Models;
using ApiEcommerce.Models.DTO;
using ApiEcommerce.Models.DTO.Responses;
using ApiEcommerce.Repository;
using ApiEcommerce.Repository.IRepository;
using Asp.Versioning;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace ApiEcommerce.Controllers
{
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiController]
    [Authorize(Roles = Roles.Admin)]
    //[ApiVersion("1.0")]
    //[ApiVersion("2.0")]
    [ApiVersionNeutral]
    public class ProductsController : ControllerBase
    {
        private readonly IProductRepository _productRepository;
        private readonly ICategoryRepository _categoryRepository;
        private readonly IMapper _mapper;

        public ProductsController(IProductRepository productRepository ,
            ICategoryRepository categoryRepository,
            IMapper mapper)
        {
            _productRepository = productRepository;
            _categoryRepository = categoryRepository;
            _mapper = mapper;
        }

        [HttpGet]
        [AllowAnonymous]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]//solo documenta los posibles resultados del endpoint.
        [ProducesResponseType(StatusCodes.Status200OK)]//solo documenta los posibles resultados del endpoint.
        public ActionResult<List<ProductDTO>> Get()
        {
            var products = _productRepository.GetProducts();
            var productsDTO = _mapper.Map<List<ProductDTO>>(products);
            return Ok(productsDTO);
        }

        [HttpGet("{productId:int}", Name = "GetProduct")]
        [AllowAnonymous]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]//solo documenta los posibles resultados del endpoint.
        [ProducesResponseType(StatusCodes.Status400BadRequest)]//solo documenta los posibles resultados del endpoint.
        [ProducesResponseType(StatusCodes.Status404NotFound)]//solo documenta los posibles resultados del endpoint.
        [ProducesResponseType(StatusCodes.Status200OK)]//solo documenta los posibles resultados del endpoint.
        public ActionResult<ProductDTO> Get(int productId)
        {
            var product = _productRepository.GetProduct(productId);
            if (product is null)
            {
                return NotFound($"Producto con el {productId} No Existe");
            }
            var productDTO = _mapper.Map<ProductDTO>(product);

            return Ok(productDTO);
        }

        [HttpGet("Paged", Name = "GetProductsInPage")]
        [AllowAnonymous]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]//solo documenta los posibles resultados del endpoint.
        [ProducesResponseType(StatusCodes.Status400BadRequest)]//solo documenta los posibles resultados del endpoint.
        [ProducesResponseType(StatusCodes.Status404NotFound)]//solo documenta los posibles resultados del endpoint.
        [ProducesResponseType(StatusCodes.Status200OK)]//solo documenta los posibles resultados del endpoint.
        public ActionResult<ProductDTO> GetProductsInPage([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 5)
        {
            if (pageNumber < 1 || pageSize < 1) {
                return BadRequest("Los parametros de paginacion no son validos.");
            }

            var totalProducts = _productRepository.GetTotalProducts();
            var totalPages = (int)Math.Ceiling((double)totalProducts / pageSize);
            if (pageNumber > totalPages)
            {
                return NotFound("No hay mas paginas disponibles");
            }
            var products = _productRepository.GetProductsInPages(pageNumber, pageSize);
            var productDTO = _mapper.Map<List<ProductDTO>>(products);
            var paginationResponse = new PaginationResponse<ProductDTO>
            {
                TotalPages = totalPages,
                PageNumber = pageNumber,
                PageSize = pageSize,
                Items   = productDTO
            };

            return Ok(paginationResponse);
        }

        [HttpGet("seachProductbyCategory/{categoryId:int}", Name = "GetProductCategory")]
        [AllowAnonymous]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]//solo documenta los posibles resultados del endpoint.
        [ProducesResponseType(StatusCodes.Status400BadRequest)]//solo documenta los posibles resultados del endpoint.
        [ProducesResponseType(StatusCodes.Status404NotFound)]//solo documenta los posibles resultados del endpoint.
        [ProducesResponseType(StatusCodes.Status200OK)]//solo documenta los posibles resultados del endpoint.
        public ActionResult<List<ProductDTO>> GetProductsByCategory(int categoryId)
        {
            var products = _productRepository.GetProductsForCategory(categoryId);
            if (products.Count == 0)
            {
                return NotFound($"Los Productos con la Categoria {categoryId} No Existen");
            }
            var productsDTO = _mapper.Map<List<ProductDTO>>(products);

            return Ok(productsDTO);
        }

        [HttpGet("seachProductbyNameDesc/{seachTerm}", Name = "SearchProducts")]
        [AllowAnonymous]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]//solo documenta los posibles resultados del endpoint.
        [ProducesResponseType(StatusCodes.Status400BadRequest)]//solo documenta los posibles resultados del endpoint.
        [ProducesResponseType(StatusCodes.Status404NotFound)]//solo documenta los posibles resultados del endpoint.
        [ProducesResponseType(StatusCodes.Status200OK)]//solo documenta los posibles resultados del endpoint.
        public ActionResult<List<ProductDTO>> SearchProducts(string seachTerm)
        {
            var products = _productRepository.SearchProducts(seachTerm);
            if (products.Count == 0)
            {
                return NotFound($"Los Productos con el nombre {seachTerm} No Existen");
            }
            var productsDTO = _mapper.Map<List<ProductDTO>>(products);

            return Ok(productsDTO);
        }

        [HttpPatch("buyProduct/{name}/{quantity:int}", Name = "BuyProduct")]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]//solo documenta los posibles resultados del endpoint.
        [ProducesResponseType(StatusCodes.Status400BadRequest)]//solo documenta los posibles resultados del endpoint.
        [ProducesResponseType(StatusCodes.Status404NotFound)]//solo documenta los posibles resultados del endpoint.
        [ProducesResponseType(StatusCodes.Status200OK)]//solo documenta los posibles resultados del endpoint.
        public ActionResult<List<ProductDTO>> BuyProduct(string name, int quantity)
        {

            if (string.IsNullOrEmpty(name) || quantity <= 0)
            {
                return BadRequest("El nombre del Producto o la Cantidad no son validos.");
            }
            
            var productExist = _productRepository.ProductExists(name);
            if (!productExist)
            {
                return NotFound($"El nombre del Producto {name} No existe.");
            }

            if(!_productRepository.BuyProduct(name, quantity))
            {
                ModelState.AddModelError("Custom Error",
                    $"No se pudo comprar el Producto {name} o la Cantidad solicita es mayor al stock disponible.");
                return BadRequest(ModelState);
            }
            var units = quantity == 1 ? "unidad" : "unidades";
            return Ok($"Se compro la cantidad {quantity} {units} del producto {name}");
           
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]//solo documenta los posibles resultados del endpoint.
        [ProducesResponseType(StatusCodes.Status400BadRequest)]//solo documenta los posibles resultados del endpoint.
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]//solo documenta los posibles resultados del endpoint.
        [ProducesResponseType(StatusCodes.Status201Created)]//solo documenta los posibles resultados del endpoint.
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]//solo documenta los posibles resultados d
        public IActionResult Post([FromForm] CreateProductDTO createProductDTO)
        {
            if (createProductDTO is null)
            {
                return BadRequest(ModelState);
            }
            if (_productRepository.ProductExists(createProductDTO.Name))
            {
                ModelState.AddModelError("CustomError", "Producto ya existe");
                return BadRequest(ModelState);
            }

            if (!_categoryRepository.CategoryExists(createProductDTO.CategoryId))
            {
                ModelState.AddModelError("CustomError", $"Categoria {createProductDTO.CategoryId} No existe");
                return BadRequest(ModelState);
            }

            var product = _mapper.Map<Product>(createProductDTO);
            //agregando imagen
            if (createProductDTO.Image is not null)
            {
                UploadProductImage(createProductDTO, product);
            }
            else
            {
                product.ImgeUrl = "https://placehold.co/600x400";
            }
            if (!_productRepository.CreateProduct(product))
            {
                ModelState.AddModelError("CustomError", $"Algo salio mal al guardar el registro {product.Name}");
                return StatusCode(500, ModelState);
            }
            var createdPrd = _productRepository.GetProduct(product.ProductId);
            var prodDTO = _mapper.Map<ProductDTO>(createdPrd);
            return CreatedAtRoute("GetProduct", new { productId = product.ProductId }, prodDTO);
        }

        private void UploadProductImage(dynamic productDTO, Product product)
        {
            string fileName = product.ProductId + Guid.NewGuid().ToString() + Path.GetExtension(productDTO.Image.FileName);
            var imageFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "ProductsImages");
            if (!Directory.Exists(imageFolder))
            {
                Directory.CreateDirectory(imageFolder);
            }
            var filePath = Path.Combine(imageFolder, fileName);
            FileInfo file = new FileInfo(filePath);
            if (file.Exists)
            {
                file.Delete();
            }
            using var fileStream = new FileStream(filePath, FileMode.Create);
            productDTO.Image.CopyTo(fileStream);
            var baseUrl = $"{HttpContext.Request.Scheme}://{HttpContext.Request.Host.Value}{HttpContext.Request.PathBase.Value}";
            product.ImgeUrl = $"{baseUrl}/ProductsImages/{fileName}";
            product.ImgeUrlLocal = filePath;
        }

        [HttpPut("{productId:int}", Name ="UpdateProduct")]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]//solo documenta los posibles resultados del endpoint.
        [ProducesResponseType(StatusCodes.Status400BadRequest)]//solo documenta los posibles resultados del endpoint.
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]//solo documenta los posibles resultados del endpoint.
        [ProducesResponseType(StatusCodes.Status204NoContent)]//solo documenta los posibles resultados del endpoint.
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]//solo documenta los posibles resultados d
        public IActionResult Put( int productId, [FromForm] UpdateProductDTO updateProductDTO)
        {
            if (updateProductDTO is null)
            {
                return BadRequest(ModelState);
            }
            if (!_productRepository.ProductExists(productId))
            {
                ModelState.AddModelError("CustomError", "Producto No existe");
                return BadRequest(ModelState);
            }

            if (!_categoryRepository.CategoryExists(updateProductDTO.CategoryId))
            {
                ModelState.AddModelError("CustomError", $"Categoria {updateProductDTO.CategoryId} No existe");
                return BadRequest(ModelState);
            }

            var product = _mapper.Map<Product>(updateProductDTO);
            product.ProductId =  productId;

            //agregando imagen
            if (updateProductDTO.Image is not null)
            {
                UploadProductImage(updateProductDTO, product);
            }
            else
            {
                product.ImgeUrl = "https://placehold.co/600x400";
            }

            if (!_productRepository.UpdateProduct(product))
            {
                ModelState.AddModelError("CustomError", $"Algo salio mal al actualizar el registro {product.Name}");
                return StatusCode(500, ModelState);
            }
            return NoContent();
        }


        [HttpDelete("{productId:int}", Name = "DeleteProduct")]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]//solo documenta los posibles resultados del endpoint.
        [ProducesResponseType(StatusCodes.Status400BadRequest)]//solo documenta los posibles resultados del endpoint.
        [ProducesResponseType(StatusCodes.Status404NotFound)]//solo documenta los posibles resultados del endpoint.
        [ProducesResponseType(StatusCodes.Status204NoContent)]//solo documenta los posibles resultados del endpoint.
        public ActionResult<ProductDTO> Delete(int productId)
        {
            if (productId <= 0)
            {
                return BadRequest(ModelState);
            }

            var product = _productRepository.GetProduct(productId);
            if (product is null)
            {
                return NotFound($"Producto con el {productId} No Existe");
            }

            if (!_productRepository.DeleteProduct(product))
            {
                ModelState.AddModelError("CustomError", $"Algo salio mal al eliminar el registro {product.Name}");
                return StatusCode(500, ModelState);
            }

            return NoContent();
        }

    }

}
