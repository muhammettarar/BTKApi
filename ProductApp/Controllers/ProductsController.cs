using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProductApp.Data;
using ProductApp.Models;

namespace ProductApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly ILogger<ProductsController> _logger;

        public ProductsController(ILogger<ProductsController>? logger)
        {
            _logger = logger;
        }
        [HttpGet]
        public IActionResult GetProductList()
        {
            List<Product> values = new List<Product>()
            {
                new Product(){Id=1,ProductName="Computer"},
                new Product(){Id=2,ProductName="Mouse"}
            };
            return Ok(values);
        }

        [HttpGet("getListId/{id}")]
        public IActionResult GetListById([FromRoute] int id)
        {
            try
            {
                var value = ApplicationContext.Books.Where(x => x.BookId == id).FirstOrDefault();
                throw new Exception("Pırt");
                return Ok(value);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        [HttpPost]
        public IActionResult AddBook(BookModel bookModel)
        {
            if (bookModel == null)
                return BadRequest("Boş Veri");
            ApplicationContext.Books.Add(bookModel);
            return StatusCode(201, bookModel);
        }
        [HttpGet("GetBookList")]
        public IActionResult GetListBook()
        {
            var values = ApplicationContext.Books;
            return Ok(values);
        }
        [HttpPut("{id}")]
        public IActionResult UpdateBook(int id, BookModel bookModel)
        {

            var checkBook = ApplicationContext.Books.Find(x => x.BookId.Equals(id));
            if (checkBook is null)
            {
                return NotFound();
            }
            else
            {
                bookModel.BookId = checkBook.BookId;
                ApplicationContext.Books.Remove(checkBook);
                ApplicationContext.Books.Add(bookModel);
                return Ok();
            }
        }

        [HttpDelete("Delete")]
        public IActionResult DeleteBook(int id)
        {
            ApplicationContext.Books.Clear();
            return Ok("Silindiiiiiii");
        }
    }
}