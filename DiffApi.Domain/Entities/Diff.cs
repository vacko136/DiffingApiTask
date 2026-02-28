namespace DiffApi.Domain.Entities
{
    public class Diff
    {
        public string Id { get; private set; }

        public byte[]? Left { get; private set; }
        public byte[]? Right { get; private set; }

        public Diff(string id)
        {
            Id = id;
        }

        public void SetLeft(byte[] data) => Left = data;
        public void SetRight(byte[] data) => Right = data;

        public bool HasBothSides() => Left != null && Right != null;
    }
}
