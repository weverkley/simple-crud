using CRUD.Api.Models;
using CRUD.Application.DTOs;
using CRUD.Application.Interfaces;
using CRUD.Application.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace CRUD.Api.Controllers
{
    [ApiController]
    [Route("api/v1/genres")]
    public class GenresController : ControllerBase
    {
        private readonly IGenreService _genreService;

        public GenresController(IGenreService genreService)
        {
            _genreService = genreService;
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<ApiResponse<IReadOnlyList<GenreDto>>>> GetAll()
        {
            var genres = await _genreService.GetAllAsync();
            return Ok(ApiResponse<IReadOnlyList<GenreDto>>.Ok(genres));
        }

        [HttpGet("{id:guid}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<GenreDto>>> GetById(Guid id)
        {
            var genre = await _genreService.GetByIdAsync(id);
            if (genre == null)
            {
                return NotFound(ApiResponse<GenreDto>.Fail("Genero nao encontrado"));
            }

            return Ok(ApiResponse<GenreDto>.Ok(genre));
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<ApiResponse<GenreDto>>> Create([FromBody] GenreCreateUpdateViewModel model)
        {
            var result = await _genreService.CreateAsync(model);
            if (!result.Success)
            {
                return BadRequest(ApiResponse<GenreDto>.Fail(result.ErrorMessage));
            }

            return CreatedAtAction(nameof(GetById), new { id = result.Data!.Id }, ApiResponse<GenreDto>.Ok(result.Data!, "Genero criado"));
        }

        [HttpPut("{id:guid}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<object>>> Update(Guid id, [FromBody] GenreCreateUpdateViewModel model)
        {
            var result = await _genreService.UpdateAsync(id, model);
            if (!result.Success)
            {
                return result.ErrorType == Application.Common.ServiceErrorType.NotFound
                    ? NotFound(ApiResponse<object>.Fail(result.ErrorMessage))
                    : BadRequest(ApiResponse<object>.Fail(result.ErrorMessage));
            }

            return Ok(ApiResponse<object>.Ok(new { id }, "Genero atualizado"));
        }

        [HttpDelete("{id:guid}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<object>>> Delete(Guid id)
        {
            var result = await _genreService.DeleteAsync(id);
            if (!result.Success)
            {
                return result.ErrorType == Application.Common.ServiceErrorType.NotFound
                    ? NotFound(ApiResponse<object>.Fail(result.ErrorMessage))
                    : BadRequest(ApiResponse<object>.Fail(result.ErrorMessage));
            }

            return Ok(ApiResponse<object>.Ok(new { id }, "Genero removido"));
        }
    }
}
