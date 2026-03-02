using System.Text.Json.Serialization;

namespace Teste_jj_4.Models
{
    public class Status
    {
        [JsonPropertyName("forceSensitive")]
        public bool ForceSensitive { get; set; }

        [JsonPropertyName("alignment")]
        public string Alignment { get; set; }
    }
}
