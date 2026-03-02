using System.Text.Json;
using Teste_jj_4.Models;

namespace Teste_jj_4.Repositories
{

    public class CharacterRepository : ICharacterRepository
    {
        private readonly IWebHostEnvironment _environment;
        private readonly string _filePath;
        private readonly JsonSerializerOptions _jsonOptions;

        public CharacterRepository(IWebHostEnvironment environment)
        {
            _environment = environment;
            _filePath = Path.Combine(_environment.ContentRootPath, "Data", "characters.json");
            _jsonOptions = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
                WriteIndented = true
            };
        }
               
        public async Task<List<Character>> GetAllAsync()
        {
            if (!File.Exists(_filePath))
                return new List<Character>();

            var json = await File.ReadAllTextAsync(_filePath);
            return JsonSerializer.Deserialize<List<Character>>(json, _jsonOptions)
                    ?? new List<Character>();
        }

        
        public async Task<Character> GetByIdAsync(int id)
        {
            var characters = await GetAllAsync();
            return characters.FirstOrDefault(c => c.Id == id);
        }

        
        public async Task<Character> CreateAsync(Character character)
        {
            var characters = await GetAllAsync();
            character.Id = characters.Any() ? characters.Max(c => c.Id) + 1 : 1;
            characters.Add(character);

            var json = JsonSerializer.Serialize(characters, _jsonOptions);
            await File.WriteAllTextAsync(_filePath, json);

            return character;
        }

       
        public async Task<Character> UpdateAsync(int id, Character character)
        {
            var characters = await GetAllAsync();
            var index = characters.FindIndex(c => c.Id == id);

            if (index == -1)
                return null;

            character.Id = id;
            characters[index] = character;

            var json = JsonSerializer.Serialize(characters, _jsonOptions);
            await File.WriteAllTextAsync(_filePath, json);

            return character;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var characters = await GetAllAsync();
            var character = characters.FirstOrDefault(c => c.Id == id);

            if (character == null)
                return false;

            characters.Remove(character);
            var json = JsonSerializer.Serialize(characters, _jsonOptions);
            await File.WriteAllTextAsync(_filePath, json);

            return true;
        }

    }
}
