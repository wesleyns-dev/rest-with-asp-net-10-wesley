using Microsoft.AspNetCore.Mvc;
using RestWithASPNET10.Data.DTO.V1;
using RestWithASPNET10.Model;
using RestWithASPNET10.Services;

namespace RestWithASPNET10.Controllers.V1
{
    [ApiController]
    [Route("api/[controller]/v1")]
    public class BookController : ControllerBase
    {
        private readonly IBookService _bookService;
        private readonly ILogger<BookController> _logger;

        public BookController(IBookService bookService, ILogger<BookController> logger)
        {
            _bookService = bookService;
            _logger = logger;
        }

        [HttpGet]
        public IActionResult Get()
        {
            _logger.LogInformation("Fetching all books");
            return Ok(_bookService.FindAll());
        }

        [HttpGet("{id}")]
        public IActionResult Get(long id)
        {
            _logger.LogInformation("Fetching book with ID {id}", id);
            var book = _bookService.FindById(id);

            if (book == null) 
            {
                _logger.LogWarning("Book with ID {id} not found", id);
                return NotFound();
            }
            
            return Ok(book);
        }

        [HttpPost]
        public IActionResult Post([FromBody] BookDTO book) 
        {
            _logger.LogInformation("Creating new Book: {title}", book.Title);
            var createdBook = _bookService.Create(book);

            if (createdBook == null)
            {
                _logger.LogError("Failed to create book with title {title}", book.Title);
                return NotFound();
            }

            Response.Headers.Add("X-API-Deprecated", "true");
            Response.Headers.Add("X-API-Deprecation-Date", "2026-12-31");

            return Ok(createdBook);
        }

        [HttpPut]
        public IActionResult Put([FromBody] BookDTO book) 
        {
            _logger.LogInformation("Updating book with ID {id}", book.id);
            var updatedBook = _bookService.Update(book);

            if (updatedBook == null)
            {
                _logger.LogError("Failed to update book with ID {id}", book.id);
                return NotFound();
            }
            _logger.LogDebug("Book update successfully: {title}", book.Title);
            return Ok(updatedBook);
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            _logger.LogInformation("Deleting book with ID {id}", id);
            _bookService.Delete(id);
            _logger.LogDebug("Book with ID {id} deleted succesfully", id);
            return NoContent();
        }
    }
}
