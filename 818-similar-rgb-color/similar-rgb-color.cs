public class Solution
{
    public string SimilarRGB(string color)
    {
        Span<char> buf = ['#','#','#','#','#','#','#'];

        for (var i = 1; i <= 5; i += 2)
        {
            var src = Hex2Int(color[i]) << 4 | Hex2Int(color[i + 1]);
            var div = src / 17;
            var low = div * 17;
            var hgh = low + 17;
            var dst = (hgh - src < src - low) ? div + 1 : div;
            var hex = Int2Hex(dst);
            buf[i] = buf[i + 1] = hex;
        }

        return new string(buf);

        int Hex2Int(char c) => c <= '9' ? c - '0' : c - 'a' + 10;

        char Int2Hex(int n) => (char)(n <= 9 ? n + '0' : n + 'a' - 10);
    }
}