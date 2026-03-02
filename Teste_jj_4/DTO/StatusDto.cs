using System.Text.Json.Serialization;

namespace Teste_jj_4.DTO
{
    public class StatusDto
    {
        [JsonPropertyName("forceSensitive")]
        public bool ForceSensitive { get; set; }

        [JsonPropertyName("alignment")]
        public string Alignment { get; set; }
    }
}
