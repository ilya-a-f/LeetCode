public class Bitset
{
    int size = 0;
    int setBits = 0;
    byte[] store = [];
    byte flip = 0;

    public Bitset(int size)
    {
        this.size = size;
        this.store = new byte[size];
    }

    public void Fix(int idx)
    {
        setBits += (flip ^ 1) - store[idx];
        store[idx] = flip;
        store[idx] ^= 1;
    }

    public void Unfix(int idx)
    {
        setBits += flip - store[idx];
        store[idx] = flip;
    }

    public void Flip() => flip ^= 1;

    public bool All() => flip == 0 ? setBits == size : setBits == 0;

    public bool One() => flip == 0 ? setBits != 0 : setBits != size;

    public int Count() => flip == 0 ? setBits : size - setBits;

    public string ToString() => string.Create(size, 0, (span, _) =>
    {
        for (var i = 0; i < size; i++)
            span[i] = (char)('0' + store[i] ^ flip);
    });
}