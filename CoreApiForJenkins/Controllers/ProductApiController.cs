using CoreApiForJenkins.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CoreApiForJenkins.Controllers
{
   // [Route("api/[controller]")]
    [ApiController]
    public class ProductApiController : ControllerBase
    {
       CoreapidbContext db;
        public ProductApiController(CoreapidbContext db)
        {
            this.db = db;
        }
        [HttpGet]
        [Route("api/product")]
        public List<TblProduct> GetProducts()
        {
            return db.TblProducts.ToList();
        }
        [HttpGet]
        [Route("api/product/{id}")]
        public TblProduct  GetProduct(int id)
        {
            return db.TblProducts.Find(id);
        }
    }
}
