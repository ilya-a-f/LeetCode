public class Solution
{
    public string FindLexSmallestString(string s, int a, int b)
    {
        var result = s;
        var visited = new HashSet<int>();
        var buffer = s.ToCharArray().AsSpan();
        ApplyOperations(buffer);
        return result;

        void ApplyOperations(Span<char> buffer)
        {
            var hashCode = new HashCode();
            foreach (var c in buffer)
                hashCode.Add(c);

            if (!visited.Add(hashCode.ToHashCode()))
                return;

            if (MemoryExtensions.CompareTo(buffer, result, StringComparison.Ordinal) < 0)
                result = new string(buffer);

            ApplyOperation1(buffer);
            ApplyOperations(buffer);
            CeaseOperation1(buffer);

            ApplyOperation2(buffer);
            ApplyOperations(buffer);
            CeaseOperation2(buffer);
        }

        void ApplyOperation1(Span<char> buffer)
        {
            for (var i = 1; i < buffer.Length; i += 2)
            {
                var next = (buffer[i] + a - '0') % 10;
                buffer[i] = (char)(next + '0');
            }
        }

        void CeaseOperation1(Span<char> buffer)
        {
            for (var i = 1; i < buffer.Length; i += 2)
            {
                var next = (buffer[i] - a - '0' + 10) % 10;
                buffer[i] = (char)(next + '0');
            }
        }

        void ApplyOperation2(Span<char> buffer)
        {
            buffer[.. ].Reverse();
            buffer[..b].Reverse();
            buffer[b..].Reverse();
        }

        void CeaseOperation2(Span<char> buffer)
        {
            buffer[..  ].Reverse();
            buffer[^b..].Reverse();
            buffer[..^b].Reverse();
        }
    }
}