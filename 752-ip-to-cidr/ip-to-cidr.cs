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
            var min = addr;
            var max = addr | ~mask;

            if (min > addrLast || addrFirst > max)
                return;
            
            if (addrFirst <= min && max <= addrLast)
            {
                result.Add(ToCIDR(addr, mask));
                return;
            }

            Dfs(addr          , mask | nextBit, nextBit >> 1);
            Dfs(addr | nextBit, mask | nextBit, nextBit >> 1);
        }

        string ToCIDR(uint addr, uint mask)
        {
            var buffer = "";

            for (var i = 3; i >= 0; i--)
            {
                var octet = (addr >> (8 * i)) % 256;
                buffer += octet.ToString() + '.';
            }

            buffer = buffer[..^1] + '/' + uint.PopCount(mask);
            return buffer;
        }
    }
}