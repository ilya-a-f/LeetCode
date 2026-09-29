public class Solution
{
    const uint FullMask = 0xFFFFFFFFU;

    public IList<string> IpToCIDR(string ip, int n)
    {
        var addrFirst = 0U;
        var span = ip.AsSpan();
        var result = new List<string>();

        foreach (var range in span.Split('.'))
        {
            var octet = uint.Parse(span[range]);
            addrFirst = (addrFirst << 8) | octet;
        }

        var addrLast = addrFirst + n - 1;
        Dfs(addr: 0, prefix: 0);
        return result;

        void Dfs(uint addr, int prefix)
        {
            var mask = prefix == 0 ? 0U : 0xFFFFFFFFU << (32 - prefix);
            var addrMin = addr;
            var addrMax = addr | ~mask;

            // non overlapping
            if (addrLast < addrMin || addrMax < addrFirst)
                return;

            // full covered
            if (addrFirst <= addrMin && addrMax <= addrLast)
            {
                result.Add(Format(addr, prefix));
                return;
            }

            var bit = 1U << (31 - prefix);
            Dfs(addr      , prefix + 1);
            Dfs(addr | bit, prefix + 1);
        }

        string Format(uint addr, int prefix)
        {
            var index = 0;
            Span<char> buffer = stackalloc char[20];

            for (var i = 3; i >= 0; i--)
            {
                var octet = (addr >> i * 8) % 256;
                octet.TryFormat(buffer[index..], out var len);
                index += len;
                buffer[index++] = '.';
            }

            {
                buffer[index - 1] = '/';
                prefix.TryFormat(buffer[index..], out var len);
                index += len;
            }

            return new string(buffer[..index]);
        }
    }
}