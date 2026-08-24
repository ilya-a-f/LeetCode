public class MRUQueue
{
    int blockWidth, blockCount;
    Block[] blocks; // array-backed circular buffers replace LinkedList nodes

    public MRUQueue(int n)
    {
        this.blockWidth = (int)Math.Sqrt(n);
        this.blockCount = (n + blockWidth - 1) / blockWidth;
        this.blocks = new Block[blockCount];

        var value = 1;
        for (var b = 0; b < blockCount; b++)
        {
            // last block may hold the remainder; all others are exactly blockWidth
            var size = Math.Min(blockWidth, n - b * blockWidth);
            blocks[b] = new Block(size);
            for (var j = 0; j < size; j++)
                blocks[b].PushBack(value++); // O(1) fill, no node allocation
        }
    }

    public int Fetch(int k)
    {
        var (block, offset) = int.DivRem(k - 1, blockWidth);

        // O(1) direct index instead of O(blockWidth) pointer traversal;
        // compaction only needed when removing from the middle (offset != 0)
        var val = offset == 0 ? blocks[block].PopFront() : blocks[block].RemoveAt(offset);

        // cascade one element from each following block's front into the previous
        // block's back — O(1) per block via circular buffer (no data shifting)
        for (var b = block; b < blockCount - 1; b++)
            blocks[b].PushBack(blocks[b + 1].PopFront());

        blocks[blockCount - 1].PushBack(val); // fetched value always lands in the last block
        return val;
    }

    // Fixed-capacity circular buffer: O(1) PopFront/PushBack, O(1) indexed Get,
    // O(blockWidth) RemoveAt only for the single affected block per Fetch call.
    class Block
    {
        int[] buf;
        int head, count;

        public Block(int capacity) => buf = new int[capacity];

        public int PopFront()
        {
            var val = buf[head];
            head = (head + 1) % buf.Length;
            count--;
            return val;
        }

        public void PushBack(int val)
        {
            buf[(head + count) % buf.Length] = val;
            count++;
        }

        public int RemoveAt(int offset)
        {
            var idx = (head + offset) % buf.Length;
            var val = buf[idx];
            // shift only the elements after offset left by one (keeps front fixed)
            for (var i = offset; i < count - 1; i++)
                buf[(head + i) % buf.Length] = buf[(head + i + 1) % buf.Length];
            count--;
            return val;
        }
    }
}