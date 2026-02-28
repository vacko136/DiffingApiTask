using DiffApi.Domain.Entities;
using System.Text.Json.Serialization;

namespace DiffApi.Api.Models
{
    public class DiffResponse
    {
        public string DiffResultType { get; set; } = default!;
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public List<DiffSegment>? Diffs { get; set; }
    }
}
