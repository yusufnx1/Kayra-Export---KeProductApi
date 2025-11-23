using KeProduct.Application.Dtos;
using KeProduct.Application.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace KeProduct.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly IProductService _service;

        public ProductController(IProductService service)
        {
            _service = service;
        }

        // GET api/products
        [HttpGet]
        public async Task<ActionResult<List<ProductDto>>> GetAll()
        {
            var products = await _service.GetAllAsync();

            // Listenin boş olması da başarılı bir yanıttır (200 OK), ancak bilgi mesajı ekleyelim.
            if (!products.Any())
            {
                // Kullanıcıya bilgi mesajı içeren 200 OK yanıtı dönüyoruz
                return Ok(new
                {
                    Message = "Veritabanında kayıtlı hiçbir ürün bulunmamaktadır.",
                    Data = products
                });
            }

            return Ok(products); // Başarılı, ürünler listesi dönüyor
        }

        // GET api/products/5
        [HttpGet("{id:int}")]
        public async Task<ActionResult<ProductDto>> GetById(int id)
        {
            var product = await _service.GetByIdAsync(id);

            if (product == null)
            {
                // 404 Not Found - Kullanıcıya ürünün bulunamadığına dair açık mesaj
                return NotFound(new { Message = $"{id} ID'li ürün bulunamadı." });
            }

            return Ok(product); // Başarılı, ürün detayı dönüyor
        }

        // POST api/products
        [HttpPost]
        public async Task<ActionResult<ProductDto>> Create([FromBody] ProductCreateDto dto)
        {
            // Not: Burada DTO doğrulama (Model State) hatalarını da kontrol etmelisin. 
            if (!ModelState.IsValid) { return BadRequest(ModelState); }

            var created = await _service.CreateAsync(dto);

            return CreatedAtAction(
                nameof(GetById),
                new { id = created.Id },
                new { Message = $"{created.Name} adlı ürün başarıyla eklendi.", Data = created }
            );
        }

        // DELETE api/products/5
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var success = await _service.DeleteAsync(id);

            if (!success)
            {
                // 404 Not Found - Silinecek ürün bulunamadı
                return NotFound(new { Message = $"Silinmek istenen {id} ID'li ürün bulunamadı." });
            }

            // Bu, başarılı bir silme işlemi için en iyi durum kodudur.
            return NoContent();
        }
    }
}

