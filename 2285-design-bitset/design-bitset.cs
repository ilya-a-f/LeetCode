public class Bitset
{
    int size = 0;
    int setBits = 0;
    byte[] store = [];
    bool isFlipped = false;

    public Bitset(int size)
    {
        this.size = size;
        this.store = new byte[size];
    }

    public void Fix(int idx)
    {
        byte bit = (byte)(isFlipped ? 0 : 1);
        setBits += bit - store[idx];
        store[idx] = bit;
    }

    public void Unfix(int idx)
    {
        byte bit = (byte)(isFlipped ? 1 : 0);
        setBits += bit - store[idx];
        store[idx] = bit;
    }

    public void Flip() => isFlipped ^= true;

    public bool All() => isFlipped ? setBits == 0 : setBits == size;

    public bool One() => isFlipped ? setBits != size : setBits != 0;

    public int Count() => isFlipped ? size - setBits : setBits;

    public string ToString()
    {
        Span<char> buffer = stackalloc char[size];

        for (var i = 0; i < store.Length; i++)
        {
            var bit = isFlipped ? 1 - store[i] : store[i];
            buffer[i] = (char)('0' + bit);
        }

        return new string(buffer);
    }
}