
using System.Text.Json.Serialization;

namespace Teste_jj_4.Models
{
    public class Character
    {
        
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("name")]
        public string Name { get; set; }

        [JsonPropertyName("species")]
        public string Species { get; set; }

        [JsonPropertyName("birthYear")]
        public string BirthYear { get; set; }

        [JsonPropertyName("homeworld")]
        public Homeworld Homeworld { get; set; }

        [JsonPropertyName("affiliations")]
        public List<string> Affiliations { get; set; }

        [JsonPropertyName("status")]
        public Status Status { get; set; }
    }
}
