using Teste_jj_4.Models;

namespace Teste_jj_4.Repositories
{
    public interface ICharacterRepository
    {
        Task<List<Character>> GetAllAsync();
        Task<Character> GetByIdAsync(int id);
        Task<Character> CreateAsync(Character character);
        Task<Character> UpdateAsync(int id, Character character);
        Task<bool> DeleteAsync(int id);
    }
}
