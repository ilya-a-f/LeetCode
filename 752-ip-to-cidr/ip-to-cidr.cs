public class Solution
{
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
        Dfs(addr: 0, mask: 0, nextBit: 1U << 31);
        return result;

        void Dfs(uint addr, uint mask, uint nextBit)
        {
            var addrMin = addr;
            var addrMax = addr | ~mask;

            // non overlapping
            if (addrLast < addrMin || addrMax < addrFirst)
                return;

            // full covered
            if (addrFirst <= addrMin && addrMax <= addrLast)
            {
                result.Add(Format(addr, mask));
                return;
            }

            Dfs(addr          , mask | nextBit, nextBit >> 1);
            Dfs(addr | nextBit, mask | nextBit, nextBit >> 1);
        }

        string Format(uint addr, uint mask)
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
                var count = uint.PopCount(mask);
                count.TryFormat(buffer[index..], out var len);
                index += len;
            }

            return new string(buffer[..index]);
        }
    }
}