public class Solution
{
    public string FindLexSmallestString(string s, int a, int b)
    {
        var result = s;
        var visited = new HashSet<string>();
        ApplyOperations(s);
        return result;

        void ApplyOperations(string s)
        {
            if (!visited.Add(s))
                return;

            if (string.Compare(result, s) > 0)
                result = s;

            ApplyOperation1(s);
            ApplyOperation2(s);
        }

        void ApplyOperation1(string s)
        {
            var buffer = s.ToCharArray();

            for (var i = 1; i < buffer.Length; i += 2)
            {
                var next = (buffer[i] + a - '0') % 10;
                buffer[i] = (char)(next + '0');
            }

            var n = new string(buffer);
            ApplyOperations(n);
        }

        void ApplyOperation2(string s)
        {
            var buffer = s.ToCharArray();
            buffer.AsSpan(   ).Reverse();
            buffer.AsSpan(..b).Reverse();
            buffer.AsSpan(b..).Reverse();
            var n = new string(buffer);
            ApplyOperations(n);
        }
    }
}