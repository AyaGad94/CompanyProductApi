using CompanyProductApi.Data;
using CompanyProductApi.Models;
using CompanyProductApi.Models.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CompanyProductApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ProductsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/Products
        [HttpGet]
        //IEnumerable--> to send a collection of read-only data to the client. It keeps the API responses clean and flexible.
        public ActionResult<IEnumerable<ProductReadDto>> GetAllProducts() //hena ana 3mlt map mn DB entity product to a ProductReadDto w b3d kda bb3t l Dto in http response
        {
            //_context. means-->Build/modify the query

            var products = _context.Products // .Include()=eager loading  --> JOIN between related tables by default
                                   .Include(p => p.Company)  // Fetch all products and include the related Company for each product by generate a JOIN with Company table
                                   .ToList();

            var productDtos = products.Select(p => new ProductReadDto
            {
                Id = p.Id,
                Name = p.Name,
                Price = p.Price,
                Company = new CompanyReadDto
                {
                    Id = p.Company.Id,
                    Name = p.Company.Name
                }
            }).ToList(); //executes the SQL query, fetches all matching records from the database, and returns them as a List

            return Ok(productDtos);
        }

        // GET: api/Products/5
        [HttpGet("{id}")]
        public ActionResult<ProductReadDto> GetProductById(int id)
        {
            var product = _context.Products
                                  .Include(p => p.Company)
                                  .FirstOrDefault(p => p.Id == id);

            if (product == null)
                return NotFound();

            var productDto = new ProductReadDto
            {
                Id = product.Id,
                Name = product.Name,
                Price = product.Price,
                Company = new CompanyReadDto
                {
                    Id = product.Company.Id,
                    Name = product.Company.Name
                }
            };

            return Ok(productDto);
        }

        // POST: api/Products
        [HttpPost]
        public ActionResult<ProductReadDto> CreateProduct(ProductCreateDto productDto)
        {
            var company = _context.Companies.FirstOrDefault(c => c.Id == productDto.CompanyId);
            if (company == null)
            {
                return BadRequest("Company not found.");
            }

            var product = new Product
            {
                Name = productDto.Name,
                Price = productDto.Price,
                CompanyId = productDto.CompanyId
            };

            _context.Products.Add(product);
            _context.SaveChanges();

            var productReadDto = new ProductReadDto
            {
                Id = product.Id,
                Name = product.Name,
                Price = product.Price,
                Company = new CompanyReadDto
                {
                    Id = company.Id,
                    Name = company.Name
                }
            };

            return CreatedAtAction(nameof(GetProductById), new { id = product.Id }, productReadDto);
        }
    }
}
