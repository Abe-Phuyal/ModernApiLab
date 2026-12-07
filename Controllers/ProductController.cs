using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ModernApiLab.Models;
using ModernApiLab.Data;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ModernApiLab.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        private readonly AppDbContext _Context;

        public ProductsController(AppDbContext context)
        {
            _Context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Product>>> GetProducts()
        {
            return await _Context.Products.ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Product>> GetProduct(int id)
        {
            var product = await _Context.Products.FindAsync(id);

            if (product == null)
            {
                return NotFound();
            }
            return product;
        }
    }
}
