using CRUD.Api.Models;
using CRUD.Application.DTOs;
using CRUD.Application.Interfaces;
using CRUD.Application.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace CRUD.Api.Controllers
{
    [ApiController]
    [Route("api/v1/books")]
    public class BooksController : ControllerBase
    {
        private readonly IBookService _bookService;

        public BooksController(IBookService bookService)
        {
            _bookService = bookService;
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<ApiResponse<IReadOnlyList<BookDto>>>> GetAll()
        {
            var books = await _bookService.GetAllAsync();
            return Ok(ApiResponse<IReadOnlyList<BookDto>>.Ok(books));
        }

        [HttpGet("{id:guid}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<BookDto>>> GetById(Guid id)
        {
            var book = await _bookService.GetByIdAsync(id);
            if (book == null)
            {
                return NotFound(ApiResponse<BookDto>.Fail("Livro nao encontrado"));
            }

            return Ok(ApiResponse<BookDto>.Ok(book));
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<ApiResponse<BookDto>>> Create([FromBody] BookCreateUpdateViewModel model)
        {
            var result = await _bookService.CreateAsync(model);
            if (!result.Success)
            {
                return BadRequest(ApiResponse<BookDto>.Fail(result.ErrorMessage));
            }

            return CreatedAtAction(nameof(GetById), new { id = result.Data!.Id }, ApiResponse<BookDto>.Ok(result.Data!, "Livro criado"));
        }

        [HttpPut("{id:guid}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<object>>> Update(Guid id, [FromBody] BookCreateUpdateViewModel model)
        {
            var result = await _bookService.UpdateAsync(id, model);
            if (!result.Success)
            {
                return result.ErrorType == Application.Common.ServiceErrorType.NotFound
                    ? NotFound(ApiResponse<object>.Fail(result.ErrorMessage))
                    : BadRequest(ApiResponse<object>.Fail(result.ErrorMessage));
            }

            return Ok(ApiResponse<object>.Ok(new { id }, "Livro atualizado"));
        }

        [HttpDelete("{id:guid}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<object>>> Delete(Guid id)
        {
            var result = await _bookService.DeleteAsync(id);
            if (!result.Success)
            {
                return result.ErrorType == Application.Common.ServiceErrorType.NotFound
                    ? NotFound(ApiResponse<object>.Fail(result.ErrorMessage))
                    : BadRequest(ApiResponse<object>.Fail(result.ErrorMessage));
            }

            return Ok(ApiResponse<object>.Ok(new { id }, "Livro removido"));
        }
    }
}
