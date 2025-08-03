using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CompanyProductApi.Data;
using CompanyProductApi.Models;
using CompanyProductApi.Models.DTOs;

namespace CompanyProductApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CompanyController : ControllerBase
    {
        private readonly AppDbContext _context;

        public CompanyController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<IActionResult> CreateCompany([FromBody] CompanyCreateDto dto)
        {
            var company = new Company
            {
                Name = dto.Name,
                Products = dto.Products?.Select(p => new Product
                {
                    Name = p.Name,
                    Price = p.Price
                }).ToList()
            };

            _context.Companies.Add(company);
            await _context.SaveChangesAsync();

            var readDto = new CompanyReadDto
            {
                Id = company.Id,
                Name = company.Name,
                Products = company.Products.Select(p => new ProductReadDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    Price = p.Price
                }).ToList()
            };

            return CreatedAtAction(nameof(GetCompanyById), new { id = company.Id }, readDto);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetCompanyById(int id)
        {
            var company = await _context.Companies
                .Include(c => c.Products)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (company == null) return NotFound();

            var readDto = new CompanyReadDto
            {
                Id = company.Id,
                Name = company.Name,
                Products = company.Products.Select(p => new ProductReadDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    Price = p.Price
                }).ToList()
            };

            return Ok(readDto);
        }
    }
}
