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
        var bit = (byte)(isFlipped ? 0 : 1);
        setBits += (store[idx], bit) switch
        {
            (0, 0) =>  0,
            (0, 1) => +1,
            (1, 0) => -1,
            (1, 1) =>  0,
        };

        store[idx] = bit;
    }

    public void Unfix(int idx)
    {
        var bit = (byte)(isFlipped ? 1 : 0);

        setBits += (store[idx], bit) switch
        {
            (0, 0) =>  0,
            (0, 1) => +1,
            (1, 0) => -1,
            (1, 1) =>  0,
        };

        store[idx] = bit;
    }

    public void Flip() => isFlipped ^= true;

    public bool All() => isFlipped ? setBits == 0 : setBits == size;

    public bool One() => isFlipped ? setBits < size : setBits > 0;

    public int Count() => isFlipped ? size - setBits : setBits;

    public string ToString() => string.Concat(
        store.Select(s => isFlipped ? 1 - s : s));
}