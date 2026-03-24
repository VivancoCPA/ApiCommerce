using ApiEcommerce.Constans;
using ApiEcommerce.Data;
using ApiEcommerce.Models;
using ApiEcommerce.Models.DTO;
using ApiEcommerce.Repository.IRepository;
using Asp.Versioning;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ApiEcommerce.Controllers.V1
{
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    [ApiController]
    [Authorize(Roles ="Admin")]
    public class CategoriesController : ControllerBase
    {
        private readonly ICategoryRepository _categoryRepository;
        private readonly IMapper _mapper;

        public CategoriesController(ICategoryRepository categoryRepository , 
                IMapper mapper)
        {
            _categoryRepository = categoryRepository;
            _mapper = mapper;
        }

        // GET: api/<CategoriesController>
        [HttpGet]
        [AllowAnonymous]
        //[ResponseCache(Duration =10)]
        [ResponseCache(CacheProfileName = CacheProfiles.Default10)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]//solo documenta los posibles resultados del endpoint.
        [ProducesResponseType(StatusCodes.Status200OK)]//solo documenta los posibles resultados del endpoint.
        //[MapToApiVersion("1.0")]
        [Obsolete("Este metodo esta obsoleto. Use GetCategoryById de la version 2 en su lugar.")]
        public ActionResult<List<CategoryDTO>> Categories()
        {
            
            var categories = _categoryRepository.GetCategories();
            //var categoriesDTO =  new List<CategoryDTO>();
            //foreach (var category in categories)
            //{
            //    categoriesDTO.Add(_mapper.Map<CategoryDTO>(category));
            //}
            var categoriesDTO = _mapper.Map<List<CategoryDTO>>(categories);

            return Ok(categoriesDTO);
        }

        // GET api/<CategoriesController>/5
        [HttpGet("{id}", Name ="GetCategory")]
        [AllowAnonymous]
        //[ResponseCache(Duration = 10)]
        [ResponseCache(CacheProfileName = CacheProfiles.Default20)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]//solo documenta los posibles resultados del endpoint.
        [ProducesResponseType(StatusCodes.Status400BadRequest)]//solo documenta los posibles resultados del endpoint.
        [ProducesResponseType(StatusCodes.Status404NotFound)]//solo documenta los posibles resultados del endpoint.
        [ProducesResponseType(StatusCodes.Status200OK)]//solo documenta los posibles resultados del endpoint.
        public ActionResult<CategoryDTO> Get(int id)
        {
            
            var category =  _categoryRepository.GetCategory(id);
            if (category is null)
            { 
                return NotFound($"La Categoria con el {id} No Existe");
            }
            var categoryDTO = _mapper.Map<CategoryDTO>(category);

            return Ok(categoryDTO);
        }

        // POST api/<CategoriesController>
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]//solo documenta los posibles resultados del endpoint.
        [ProducesResponseType(StatusCodes.Status400BadRequest)]//solo documenta los posibles resultados del endpoint.
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]//solo documenta los posibles resultados del endpoint.
        [ProducesResponseType(StatusCodes.Status201Created)]//solo documenta los posibles resultados del endpoint.
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]//solo documenta los posibles resultados del endpoint.
        public IActionResult Post([FromBody] CategoryCreacionDTO categoryCreacionDTO)
        {
            if (categoryCreacionDTO is null)
            {
                return BadRequest(ModelState);
            }
            if (_categoryRepository.CategoryExists(categoryCreacionDTO.Name))
            {
                ModelState.AddModelError("CustomError", "Categoria ya existe");
                return BadRequest(ModelState);
            }

            var category = _mapper.Map<Category>(categoryCreacionDTO);
            if (!_categoryRepository.CreateCategory(category))
            {
                ModelState.AddModelError("CustomError", $"Algo salio mal al guardar el registro {category.Name}");
                return StatusCode(500, ModelState);
            }
            return CreatedAtRoute("GetCategory", new { id = category.Id }, category);
        }

        // PUT api/<CategoriesController>/5
        [HttpPatch("{id}",Name ="updateCategory")]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]//solo documenta los posibles resultados del endpoint.
        [ProducesResponseType(StatusCodes.Status400BadRequest)]//solo documenta los posibles resultados del endpoint.
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]//solo documenta los posibles resultados del endpoint.
        [ProducesResponseType(StatusCodes.Status404NotFound)]//solo documenta los posibles resultados del endpoint.
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]//solo documenta los posibles resultados del endpoint.
        public IActionResult Patch(int id, [FromBody] CategoryCreacionDTO categoryUpdateDTO)
        {
            if (!_categoryRepository.CategoryExists(id))
            {
                return NotFound($"La Categoria con el {id} No Existe");
            }
            if (categoryUpdateDTO is null)
            {
                return BadRequest(ModelState);
            }
            if (_categoryRepository.CategoryExists(categoryUpdateDTO.Name))
            {
                ModelState.AddModelError("CustomError", "Categoria ya existe");
                return BadRequest(ModelState);
            }
            var category = _mapper.Map<Category>(categoryUpdateDTO);
            category.Id = id;
            if (!_categoryRepository.UpdateCategory(category))
            {
                ModelState.AddModelError("CustomError", $"Algo salio mal al guardar el registro {category.Name}");
                return StatusCode(500, ModelState);
            }
            return NoContent();
        }

        // DELETE api/<CategoriesController>/5
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]//solo documenta los posibles resultados del endpoint.
        [ProducesResponseType(StatusCodes.Status400BadRequest)]//solo documenta los posibles resultados del endpoint.
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]//solo documenta los posibles resultados del endpoint.
        [ProducesResponseType(StatusCodes.Status404NotFound)]//solo documenta los posibles resultados del endpoint.
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]//solo documenta los posibles resultados del endpoint.
        public IActionResult Delete(int id)
        {
            if (!_categoryRepository.CategoryExists(id))
            {
                return NotFound($"La Categoria con el {id} No Existe");
            }

            var category = _categoryRepository.GetCategory(id);
            if (category is null)
            {
                return NotFound($"La Categoria con el {id} No Existe");
            }
            if (!_categoryRepository.DeleteCategory(category))
            {
                ModelState.AddModelError("CustomError", $"Algo salio mal al eliminar el registro {category.Name}");
                return StatusCode(500, ModelState);
            }
            return NoContent();
        }
    }
}
