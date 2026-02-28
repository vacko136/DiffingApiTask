using System.Text.Json.Serialization;

namespace DiffApi.Domain.Entities
{
    public class DiffResult
    {
        public DiffResultType DiffResultType { get; set; }

        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public List<DiffSegment>? Diffs { get; set; }
    }

    public class DiffSegment
    {
        public int Offset { get; set; }
        public int Length { get; set; }
    }
}
