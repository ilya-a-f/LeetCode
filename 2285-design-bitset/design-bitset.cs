public class Bitset
{
    BitArray bits; int count; bool flip;

    public Bitset(int size) => bits = new(size);

    public void Fix(int idx)
    {
        count -= Convert.ToInt32(bits[idx]);
        count += Convert.ToInt32(!flip);
        bits[idx] = !flip;
    }

    public void Unfix(int idx)
    {
        count -= Convert.ToInt32(bits[idx]);
        count += Convert.ToInt32(flip);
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
            var bit = bits[i] ^ flip ? 1 : 0;
            span[i] = (char)('0' + bit);
        }
    });
}