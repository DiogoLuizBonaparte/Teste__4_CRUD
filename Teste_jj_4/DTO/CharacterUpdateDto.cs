using System.Text.Json.Serialization;
using Teste_jj_4.Models;

namespace Teste_jj_4.DTO
{
    public class CharacterUpdateDto
    {
        [JsonPropertyName("name")]
        public string Name { get; set; }

        [JsonPropertyName("species")]
        public string Species { get; set; }

        [JsonPropertyName("birthYear")]
        public string BirthYear { get; set; }

        [JsonPropertyName("homeworld")]
        public HomeworldDto Homeworld { get; set; }

        [JsonPropertyName("affiliations")]
        public List<string> Affiliations { get; set; }

        [JsonPropertyName("status")]
        public StatusDto Status { get; set; }
    }
}
