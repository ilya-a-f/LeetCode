public class Solution
{
    public IList<string> IpToCIDR(string ip, int n)
    {
        var result = new List<string>();
        var buffer = new StringBuilder();

        var addrStart = ParseIP(ip);
        var addrEnd = (uint)(addrStart + n - 1);
        var commonPrefix = BitOperations.LeadingZeroCount(addrStart ^ addrEnd);
        Dfs(prefixLen: commonPrefix, blockAddr: addrStart);

        return result;

        void Dfs(int prefixLen, uint blockAddr)
        {
            var suffixLen = sizeof(uint) * 8 - prefixLen;
            var suffixMask = (uint)((1UL << suffixLen) - 1);
            var blockStart = blockAddr & ~suffixMask;
            var blockEnd = blockAddr | suffixMask;

            // block range fully covered by address range
            if (addrStart <= blockStart && blockEnd <= addrEnd)
            {
                result.Add(FormatCIDR(blockStart, prefixLen));
                return;
            }

            // block range overlapping with address range
            if (blockStart <= addrEnd && addrStart <= blockEnd)
            {
                Dfs(prefixLen + 1, blockStart);
                Dfs(prefixLen + 1, blockStart | 1U << (suffixLen - 1));
            }
        }

        uint ParseIP(ReadOnlySpan<char> span)
        {
            var addr = 0U;

            foreach (var range in span.Split('.'))
                addr = addr << 8 | uint.Parse(span[range]);

            return addr;
        }

        string FormatCIDR(uint blockAddr, int prefixLen)
        {
            buffer.Clear();

            for (var i = 3; i >= 0; i--)
            {
                var octet = (blockAddr >> i * 8) % 256;
                buffer.Append(octet);
                buffer.Append('.');
            }

            buffer[^1] = '/';
            buffer.Append(prefixLen);
            return buffer.ToString();
        }
    }
}