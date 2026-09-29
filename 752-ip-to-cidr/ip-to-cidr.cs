public class Solution
{
    public IList<string> IpToCIDR(string ip, int n)
    {
        var result = new List<string>();
        var buffer = new StringBuilder();

        var addrStart = ParseAsIP(ip);
        var addrEnd = (uint)(addrStart + n - 1);

        Dfs(networkLen: 0, blockStart: 0);
        return result;

        void Dfs(int networkLen, uint blockStart)
        {
            var hostLen = sizeof(uint) * 8 - networkLen;
            var hostMask = (uint)((1UL << hostLen) - 1);
            var blockEnd = blockStart | hostMask;

            // block range fully covered by address range
            if (addrStart <= blockStart && blockEnd <= addrEnd)
            {
                result.Add(FormatAsCIDR(blockStart, networkLen));
                return;
            }

            // block range overlapping with address range
            if (blockStart <= addrEnd && addrStart <= blockEnd)
            {
                Dfs(networkLen + 1, blockStart);
                Dfs(networkLen + 1, blockStart | 1U << hostLen - 1);
            }
        }

        uint ParseAsIP(ReadOnlySpan<char> span)
        {
            var addr = 0U;

            foreach (var range in span.Split('.'))
                addr = addr << 8 | uint.Parse(span[range]);

            return addr;
        }

        string FormatAsCIDR(uint addr, int prefix)
        {
            buffer.Clear();

            for (var i = 3; i >= 0; i--)
            {
                var octet = (addr >> i * 8) % 256;
                buffer.Append(octet);
                buffer.Append('.');
            }

            buffer[^1] = '/';
            buffer.Append(prefix);
            return buffer.ToString();
        }
    }
}