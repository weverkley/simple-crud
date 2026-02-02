using CRUD.Api.Models;
using CRUD.Application.DTOs;
using CRUD.Application.Interfaces;
using CRUD.Application.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace CRUD.Api.Controllers
{
    [ApiController]
    [Route("api/v1/authors")]
    public class AuthorsController : ControllerBase
    {
        private readonly IAuthorService _authorService;

        public AuthorsController(IAuthorService authorService)
        {
            _authorService = authorService;
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<ApiResponse<IReadOnlyList<AuthorDto>>>> GetAll()
        {
            var authors = await _authorService.GetAllAsync();
            return Ok(ApiResponse<IReadOnlyList<AuthorDto>>.Ok(authors));
        }

        [HttpGet("{id:guid}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<AuthorDto>>> GetById(Guid id)
        {
            var author = await _authorService.GetByIdAsync(id);
            if (author == null)
            {
                return NotFound(ApiResponse<AuthorDto>.Fail("Autor nao encontrado"));
            }

            return Ok(ApiResponse<AuthorDto>.Ok(author));
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<ApiResponse<AuthorDto>>> Create([FromBody] AuthorCreateUpdateViewModel model)
        {
            var result = await _authorService.CreateAsync(model);
            if (!result.Success)
            {
                return BadRequest(ApiResponse<AuthorDto>.Fail(result.ErrorMessage));
            }

            return CreatedAtAction(nameof(GetById), new { id = result.Data!.Id }, ApiResponse<AuthorDto>.Ok(result.Data!, "Autor criado"));
        }

        [HttpPut("{id:guid}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<object>>> Update(Guid id, [FromBody] AuthorCreateUpdateViewModel model)
        {
            var result = await _authorService.UpdateAsync(id, model);
            if (!result.Success)
            {
                return result.ErrorType == Application.Common.ServiceErrorType.NotFound
                    ? NotFound(ApiResponse<object>.Fail(result.ErrorMessage))
                    : BadRequest(ApiResponse<object>.Fail(result.ErrorMessage));
            }

            return Ok(ApiResponse<object>.Ok(new { id }, "Autor atualizado"));
        }

        [HttpDelete("{id:guid}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<object>>> Delete(Guid id)
        {
            var result = await _authorService.DeleteAsync(id);
            if (!result.Success)
            {
                return result.ErrorType == Application.Common.ServiceErrorType.NotFound
                    ? NotFound(ApiResponse<object>.Fail(result.ErrorMessage))
                    : BadRequest(ApiResponse<object>.Fail(result.ErrorMessage));
            }

            return Ok(ApiResponse<object>.Ok(new { id }, "Autor removido"));
        }
    }
}
