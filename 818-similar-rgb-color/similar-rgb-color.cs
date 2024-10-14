public class Solution
{
    public string SimilarRGB(string color)
    {
        Span<char> buf = ['#','#','#','#','#','#','#'];

        for (var i = 1; i < buf.Length;)
        {
            var src  = Hex2Int(color[i]) << 4 | Hex2Int(color[i + 1]);
            var dst  = (src + 17 / 2) / 17;
            buf[i++] = Int2Hex(dst);
            buf[i++] = Int2Hex(dst);
        }

        return new string(buf);

        char Int2Hex(int n) => (char)(n <= 9 ? n + '0' : n + 'a' - 10);

        int Hex2Int(char h) => h <= '9' ? h - '0' : h - 'a' + 10;
    }
}