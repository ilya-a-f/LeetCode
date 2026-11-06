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
        byte bit = (byte)(flip != 0 ? 0 : 1);
        setBits += bit - store[idx];
        store[idx] = bit;
    }

    public void Unfix(int idx)
    {
        byte bit = (byte)(flip != 0 ? 1 : 0);
        setBits += bit - store[idx];
        store[idx] = bit;
    }

    public void Flip() => flip ^= 1;

    public bool All() => flip != 0 ? setBits == 0 : setBits == size;

    public bool One() => flip != 0 ? setBits != size : setBits != 0;

    public int Count() => flip != 0 ? size - setBits : setBits;

    public string ToString() => string.Create(size, this, (span, _) =>
    {
        for (var i = 0; i < size; i++)
            span[i] = (char)('0' + store[i] ^ flip);
    });
}