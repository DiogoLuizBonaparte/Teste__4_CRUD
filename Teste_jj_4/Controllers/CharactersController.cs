using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Teste_jj_4.DTO;
using Teste_jj_4.Models;
using Teste_jj_4.Repositories;

namespace Teste_jj_4.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CharactersController : ControllerBase
    {
        private readonly ICharacterRepository _repository;

        public CharactersController(ICharacterRepository repository)
        {
            _repository = repository;
        }
        
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var characters = await _repository.GetAllAsync();
            return Ok(characters);
        }
        
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var character = await _repository.GetByIdAsync(id);
            if (character == null)
                return NotFound($"Character with ID {id} not found");

            return Ok(character);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CharacterCreateDto dto)
        {
            try
            {
                var character = new Character
                {
                    Name = dto.Name,
                    Species = dto.Species,
                    BirthYear = dto.BirthYear,
                    Homeworld = new Homeworld
                    {
                        Planet = dto.Homeworld.Planet,
                        Region = dto.Homeworld.Region
                    },
                    Affiliations = dto.Affiliations,
                    Status = new Status
                    {
                        ForceSensitive = dto.Status.ForceSensitive,
                        Alignment = dto.Status.Alignment
                    }
                };

                var newCharacter = await _repository.CreateAsync(character);
                return CreatedAtAction(nameof(GetById), new { id = newCharacter.Id }, newCharacter);
            }
            catch (Exception ex)
            {
                return BadRequest($"Error creating character: {ex.Message}");
            }
        }

        
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] CharacterUpdateDto dto)
        {
            try
            {
                if (id <= 0)
                    return BadRequest("Invalid ID");

                var character = new Character
                {
                    Name = dto.Name,
                    Species = dto.Species,
                    BirthYear = dto.BirthYear,
                    Homeworld = new Homeworld
                    {
                        Planet = dto.Homeworld.Planet,
                        Region = dto.Homeworld.Region
                    },
                    Affiliations = dto.Affiliations,
                    Status = new Status
                    {
                        ForceSensitive = dto.Status.ForceSensitive,
                        Alignment = dto.Status.Alignment
                    }
                };

                var updatedCharacter = await _repository.UpdateAsync(id, character);

                if (updatedCharacter == null)
                    return NotFound($"Character with ID {id} not found");

                return Ok(updatedCharacter);
            }
            catch (Exception ex)
            {
                return BadRequest($"Error updating character: {ex.Message}");
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var deleted = await _repository.DeleteAsync(id);

                if (!deleted)
                    return NotFound($"Character with ID {id} not found");

                return NoContent(); 
            }
            catch (Exception ex)
            {
                return BadRequest($"Error deleting character: {ex.Message}");
            }
        }
    }
}