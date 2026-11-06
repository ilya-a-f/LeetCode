public class Bitset
{
    BitArray bits; int popCount; bool lazyFlip;

    public Bitset(int size) => bits = new(size);

    public void Fix(int idx)
    {
        popCount -= Convert.ToInt32(bits[idx]);
        popCount += Convert.ToInt32(!lazyFlip);
        bits[idx] = !lazyFlip;
    }

    public void Unfix(int idx)
    {
        popCount -= Convert.ToInt32(bits[idx]);
        popCount += Convert.ToInt32(lazyFlip);
        bits[idx] = lazyFlip;
    }

    public void Flip() => lazyFlip ^= true;

    public bool All() => popCount == (lazyFlip ? 0 : bits.Length);

    public bool One() => popCount != (lazyFlip ? bits.Length : 0);

    public int Count() => lazyFlip ? bits.Length - popCount : popCount;

    public string ToString() => string.Create(bits.Length, 0, (span, _) =>
    {
        for (var i = 0; i < bits.Length; i++)
        {
            var bit = bits[i] ^ lazyFlip ? 1 : 0;
            span[i] = (char)('0' + bit);
        }
    });
}