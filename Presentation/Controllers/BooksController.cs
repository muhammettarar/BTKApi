using Entities.DataTransferObjects;
using Entities.Exceptions;
using Entities.Models;
using Entities.RequestFeatures;
using Microsoft.AspNetCore.Mvc;
using Services.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Presentation.Controllers
{
    [ApiController]
    [Route("api/Books")]
    public class BooksController : ControllerBase
    {
        private readonly IGenericService _manager;

        public BooksController(IGenericService genericService)
        {
            _manager = genericService;
        }
        [HttpGet]
        public async Task<IActionResult> GetAllBooks([FromQuery] BookParameters bookParameters)
        {
            var pagedResult = await _manager.BookService.GetAllBooks(bookParameters, false);
            Response.Headers.Add("X-Pagination", JsonSerializer.Serialize(pagedResult.metaData));
            return Ok(pagedResult.books);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetListById([FromRoute] int id)
        {
            var book = await _manager.BookService.GetOneBookbYID(id, false);
            if (book is null)
            {
                throw new BookNotFoundException(id); //Ctor ile NotFoundException base class'a değer gönderiyor...
            }
            return Ok(book);

        }
        [HttpPost]
        public IActionResult AddBook(Book bookModel)
        {
            _manager.BookService.CreateOneBook(bookModel);
            return StatusCode(201, bookModel);
        }
        [HttpGet("GetBookList")]
        public IActionResult GetListBook()
        {
            return Ok();
        }
        [HttpPut("{id}")]
        public IActionResult UpdateBook(int id, BookDtoForUpdate bookModel)
        {
            var entity = _manager.BookService.GetOneBookbYID(id, true);
            _manager.BookService.UpdateOneBook(id, bookModel, true);
            return Ok();
        }

        [HttpDelete("Delete")]
        public IActionResult DeleteBook(int id)
        {
            var value = _manager.BookService.GetOneBookbYID(id, false);
            _manager.BookService.DeleteOneBook(value.Id, false);
            return Ok("Silindiiiiiii");
        }
    }
}