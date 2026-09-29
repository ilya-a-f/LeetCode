public class Solution
{
    public IList<string> IpToCIDR(string ip, int n)
    {
        var result = new List<string>();
        var formatBuffer = new StringBuilder();

        var addrStart = ParseIP(ip);
        var addrEnd = (uint)(addrStart + n - 1);
        var commonPrefix = BitOperations.LeadingZeroCount(addrStart ^ addrEnd);
        ScanBlocksDfs(prefixLen: commonPrefix, addr: addrStart);

        return result;

        void ScanBlocksDfs(int prefixLen, uint addr)
        {
            var suffixLen = sizeof(uint) * 8 - prefixLen;
            var suffixMask = (uint)((1UL << suffixLen) - 1);
            var blockStart = addr & ~suffixMask;
            var blockEnd = addr | suffixMask;

            // block range fully covered by address range
            if (addrStart <= blockStart && blockEnd <= addrEnd)
            {
                result.Add(FormatCIDR(prefixLen, blockStart));
                return;
            }

            // block range overlapping with address range
            if (blockStart <= addrEnd && addrStart <= blockEnd)
            {
                var nextBit = 1U << (suffixLen - 1);
                ScanBlocksDfs(prefixLen + 1, blockStart);
                ScanBlocksDfs(prefixLen + 1, blockStart | nextBit);
            }
        }

        uint ParseIP(ReadOnlySpan<char> span)
        {
            var addr = 0U;

            foreach (var range in span.Split('.'))
                addr = addr << 8 | uint.Parse(span[range]);

            return addr;
        }

        string FormatCIDR(int prefixLen, uint addr)
        {
            formatBuffer.Clear();

            for (var i = 3; i >= 0; i--)
            {
                var octet = (addr >> i * 8) % 256;
                formatBuffer.Append(octet);
                formatBuffer.Append('.');
            }

            formatBuffer[^1] = '/';
            formatBuffer.Append(prefixLen);
            return formatBuffer.ToString();
        }
    }
}