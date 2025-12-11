public class Solution
{
    public string FindLexSmallestString(string s, int a, int b)
    {
        var result = s;
        var visited = new HashSet<string>();
        var buffer = s.ToCharArray();
        ApplyOperations();
        return result;

        void ApplyOperations()
        {
            var cur = new string(buffer);

            if (!visited.Add(cur))
                return;

            if (string.Compare(result, cur) > 0)
                result = cur;

            ApplyOperation1();
            ApplyOperations();
            CeaseOperation1();

            ApplyOperation2();
            ApplyOperations();
            CeaseOperation2();
        }

        void ApplyOperation1()
        {
            for (var i = 1; i < buffer.Length; i += 2)
            {
                var next = (buffer[i] + a - '0') % 10;
                buffer[i] = (char)(next + '0');
            }
        }

        void CeaseOperation1()
        {
            for (var i = 1; i < buffer.Length; i += 2)
            {
                var next = (buffer[i] - a - '0' + 10) % 10;
                buffer[i] = (char)(next + '0');
            }
        }

        void ApplyOperation2()
        {
            buffer.AsSpan(   ).Reverse();
            buffer.AsSpan(..b).Reverse();
            buffer.AsSpan(b..).Reverse();
        }

        void CeaseOperation2()
        {
            buffer.AsSpan(    ).Reverse();
            buffer.AsSpan(^b..).Reverse();
            buffer.AsSpan(..^b).Reverse();
        }
    }
}