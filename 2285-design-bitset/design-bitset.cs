public class Bitset
{
    byte flip;
    int count;
    byte[] bits;

    public Bitset(int size) => bits = new byte[size];

    public void Fix(int idx)
    {
        count += flip ^ 1;
        count -= bits[idx];
        bits[idx] = flip;
        bits[idx] ^= 1;
    }

    public void Unfix(int idx)
    {
        count += flip;
        count -= bits[idx];
        bits[idx] = flip;
    }

    public void Flip() => flip ^= 1;

    public bool All() => count == (flip == 0 ? bits.Length : 0);

    public bool One() => count != (flip != 0 ? bits.Length : 0);

    public int Count() => flip == 0 ? count : bits.Length - count;

    public string ToString() => string.Create(bits.Length, 0, (span, _) =>
    {
        for (var i = 0; i < bits.Length; i++)
            span[i] = (char)('0' + (bits[i] ^ flip));
    });
}