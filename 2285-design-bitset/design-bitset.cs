public class Bitset
{
    bool flip;
    int count;
    BitArray bits;

    public Bitset(int size) => bits = new(size);

    public void Fix(int idx)
    {
        count += flip ? 0 : 1;
        count -= bits[idx] ? 1 : 0;
        bits[idx] = flip;
        bits[idx] ^= true;
    }

    public void Unfix(int idx)
    {
        count += flip ? 1 : 0;
        count -= bits[idx] ? 1 : 0;
        bits[idx] = flip;
    }

    public void Flip() => flip ^= true;

    public bool All() => count == (flip ? 0 : bits.Length);

    public bool One() => count != (flip ? bits.Length : 0);

    public int Count() => flip ? bits.Length - count : count;

    public string ToString() => string.Create(bits.Length, 0, (span, _) =>
    {
        for (var i = 0; i < bits.Length; i++)
        {
            var bit = bits[i] ? 1 : 0;
            span[i] = (char)(flip ? '1' - bit : '0' + bit);
        }
    });
}