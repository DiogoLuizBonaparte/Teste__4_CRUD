using System.Text.Json.Serialization;

namespace Teste_jj_4.Models
{
    public class Homeworld
    {
        [JsonPropertyName("planet")]
        public string Planet { get; set; }

        [JsonPropertyName("region")]
        public string Region { get; set; }
    }
}
