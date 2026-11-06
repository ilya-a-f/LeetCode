public class Bitset
{
    byte flip;
    int count, size;
    long[] bits;

    public Bitset(int size)
    {
        var n = (size + 63) / 64;
        this.bits = new long[n];
        this.size = size;
    }

    public byte this[int idx]
    {
        get
        {
            return (byte)((bits[idx / 64] >> (idx % 64)) & 1);
        }
        set
        {
            if (value == 1)
                bits[idx / 64] |= 1L << (idx % 64);
            else
                bits[idx / 64] &= ~(1L << (idx % 64));
        }
    }

    public void Fix(int idx)
    {
        count += flip ^ 1;
        count -= this[idx];
        this[idx] = flip;
        this[idx] ^= 1;
    }

    public void Unfix(int idx)
    {
        count += flip;
        count -= this[idx];
        this[idx] = flip;
    }

    public void Flip() => flip ^= 1;

    public bool All() => count == (flip == 0 ? size : 0);

    public bool One() => count != (flip != 0 ? size : 0);

    public int Count() => flip == 0 ? count : size - count;

    public string ToString() => string.Create(size, this, (span, bs) =>
    {
        for (var i = 0; i < size; i++)
            span[i] = (char)('0' + this[i] ^ flip);
    });
}