using System.Text.Json.Serialization;

namespace Teste_jj_4.DTO
{
    public class HomeworldDto
    {
        [JsonPropertyName("planet")]
        public string Planet { get; set; }

        [JsonPropertyName("region")]
        public string Region { get; set; }
    }
}
