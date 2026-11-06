public class Bitset
{
    bool flip;
    int count;
    BitArray bits;

    public Bitset(int size) => bits = new(size);

    public void Fix(int idx)
    {
        count -= bits[idx] ? 1 : 0;
        bits[idx] = !flip;
        count += bits[idx] ? 1 : 0;
    }

    public void Unfix(int idx)
    {
        count -= bits[idx] ? 1 : 0;
        bits[idx] = flip;
        count += bits[idx] ? 1 : 0;
    }

    public void Flip() => flip ^= true;

    public bool All() => count == (flip ? 0 : bits.Length);

    public bool One() => count != (flip ? bits.Length : 0);

    public int Count() => flip ? bits.Length - count : count;

    public string ToString() => string.Create(bits.Length, 0, (span, _) =>
    {
        for (var i = 0; i < bits.Length; i++)
        {
            var bit = bits[i] ^ flip ? 1 : 0;
            span[i] = (char)('0' + bit);
        }
    });
}