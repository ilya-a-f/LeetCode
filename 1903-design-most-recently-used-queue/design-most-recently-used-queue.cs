public class MRUQueue
{
    int blockWidth, blockCount;
    LinkedList<int> linkedList;
    LinkedListNode<int>[] blockHeads;

    public MRUQueue(int n)
    {
        this.blockWidth = (int)Math.Sqrt(n);
        this.linkedList = new LinkedList<int>();
        this.blockCount = (n + blockWidth - 1) / blockWidth;
        this.blockHeads = new LinkedListNode<int>[blockCount];

        for (var i = 1; i <= n; i++)
        {
            var node = linkedList.AddLast(i);
            var block = (i - 1) / blockWidth;
            var offset = (i - 1) % blockWidth;

            if (offset == 0)
                blockHeads[block] = node;
        }
    }

    public int Fetch(int k)
    {
        var block = (k - 1) / blockWidth;
        var offset = (k - 1) % blockWidth;

        var node = blockHeads[block];
        for (var i = 0; i < offset; i++)
            node = node.Next;

        linkedList.AddLast(node.Value);

        var startBlock = offset == 0 ? block : block + 1;
        for (var b = startBlock; b < blockCount; b++)
            blockHeads[b] = blockHeads[b].Next;

        linkedList.Remove(node);
        return node.Value;
    }
}