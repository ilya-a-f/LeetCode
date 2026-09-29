public class Solution
{
    public IList<string> IpToCIDR(string ip, int n)
    {
        var addrMin = 0U;
        var span = ip.AsSpan();
        var result = new List<string>();
        var buffer = new StringBuilder();

        foreach (var range in span.Split('.'))
        {
            var octet = uint.Parse(span[range]);
            addrMin = (addrMin << 8) | octet;
        }

        var addrMax = addrMin + n - 1;
        Dfs(networkLen: 0, addrStart: 0);
        return result;

        void Dfs(int networkLen, uint addrStart)
        {
            var hostLen = 32 - networkLen;
            var hostMask = (1UL << hostLen) - 1;
            var addrEnd = addrStart | (uint)hostMask;

            // non overlapping
            if (addrMax < addrStart || addrEnd < addrMin)
                return;

            // full covered
            if (addrMin <= addrStart && addrEnd <= addrMax)
            {
                result.Add(Format(addrStart, networkLen));
                return;
            }

            Dfs(networkLen + 1, addrStart);
            Dfs(networkLen + 1, addrStart | 1U << hostLen - 1);
        }

        string Format(uint addr, int prefix)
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