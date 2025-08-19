using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using WebApplication1.Authorization;
using WebApplication1.Data;
using WebApplication1.Filter;

namespace WebApplication1.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ProductsController : ControllerBase
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly ILogger<ProductsController> logger;

        public ProductsController(ApplicationDbContext dbContext,ILogger<ProductsController> logger)
        {
            _dbContext = dbContext;
            this.logger = logger;
        }
        [HttpPost]
        [Route("")]
        public  ActionResult<int> CreateProduct(Product product, [FromHeader(Name ="Accept_language")] string languahe)
        {
            product.Id = 0;
            _dbContext.Set<Product>().Add(product);
             _dbContext.SaveChanges();

            return Ok(product.Id);

        }
        [HttpPut]
        [Route("")]
        public  ActionResult UpdateProduct(Product product)
        {
            var existingProduct = _dbContext.Set<Product>().Find(product.Id);
            existingProduct.Name = product.Name;
            existingProduct.Sku = product.Sku;
            _dbContext.Set<Product>().Update(existingProduct);
             _dbContext.SaveChanges();


            return Ok();
        }

        [HttpDelete]
        [Route("")]
        public ActionResult DeleteProduct(int id)
        {
            var existingProduct = _dbContext.Set<Product>().Find(id);
            _dbContext.Set<Product>().Remove(existingProduct);
            _dbContext.SaveChanges();
            return Ok();

        }
        [HttpGet]
        [Route("")]
        [Authorize]
        [CheckPermission(Permisson.ReadProducts)]
        public ActionResult<IEnumerable<Product>> GetProduct()
        {
            var userName = User.Identity.Name;
            var userId = ((ClaimsIdentity)User.Identity).FindFirst(ClaimTypes.NameIdentifier)?.Value; // convert User Identity to ClaimsIdentity
            var records = _dbContext.Set<Product>().ToList();
            return Ok(records);
        }

        [HttpGet]
        [Route("{id}")]
        [CheckPermission(Permisson.ReadProducts)]
        [LogSensetiveAction]
        public ActionResult<IEnumerable<Product>> GetById(int id)
        {
            logger.LogDebug("Getting product ${id}", id);
            var record = _dbContext.Set<Product>().Find(id);
            return record ==null ? NotFound(): Ok(record);
        }

    }
}
