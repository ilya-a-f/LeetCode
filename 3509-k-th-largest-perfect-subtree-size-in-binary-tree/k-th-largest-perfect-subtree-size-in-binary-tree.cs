public class Solution
{
    public int KthLargestPerfectSubtree(TreeNode root, int k)
    {
        var sizes = new List<int>();
        Dfs(root, sizes);

        if (sizes.Count < k)
            return -1;

        // QuickSelect: partially rearrange so sizes[target] holds the kth-largest
        // in O(m) average time — no full sort needed
        int target = sizes.Count - k;
        NthElement(sizes, 0, sizes.Count - 1, target);
        return sizes[target];

        static (bool IsPerfect, int Size) Dfs(TreeNode node, List<int> sizes)
        {
            if (node == null)
                return (true, 0);

            var left  = Dfs(node.left,  sizes);
            var right = Dfs(node.right, sizes);
            var size      = left.Size + right.Size + 1;
            var isPerfect = left.Size == right.Size
                         && left.IsPerfect && right.IsPerfect;

            if (isPerfect)
                sizes.Add(size);

            return (isPerfect, size);
        }

        // Iterative QuickSelect: narrows the search window until the pivot
        // lands exactly on target — only one side is ever explored per iteration
        static void NthElement(List<int> arr, int lo, int hi, int target)
        {
            while (lo < hi)
            {
                int pivot = Partition(arr, lo, hi);
                if      (pivot == target) return;          // pivot is in its final sorted position: done
                else if (pivot <  target) lo = pivot + 1; // target lies in right partition
                else                      hi = pivot - 1; // target lies in left partition
            }
        }

        // Lomuto partition with median-of-three pivot to reduce worst-case probability
        static int Partition(List<int> arr, int lo, int hi)
        {
            // Sort arr[lo], arr[mid], arr[hi] in-place; arr[mid] becomes the median
            int mid = lo + (hi - lo) / 2;
            if (arr[lo]  > arr[mid]) (arr[lo],  arr[mid]) = (arr[mid], arr[lo]);
            if (arr[lo]  > arr[hi])  (arr[lo],  arr[hi])  = (arr[hi],  arr[lo]);
            if (arr[mid] > arr[hi])  (arr[mid], arr[hi])  = (arr[hi],  arr[mid]);

            // Place median (best pivot estimate) at hi to drive Lomuto partitioning
            (arr[mid], arr[hi]) = (arr[hi], arr[mid]);

            int pivot = arr[hi], i = lo - 1;
            for (int j = lo; j < hi; j++)
            {
                if (arr[j] <= pivot)
                    (arr[++i], arr[j]) = (arr[j], arr[i]);
            }
            // Move pivot to its final sorted position
            (arr[i + 1], arr[hi]) = (arr[hi], arr[i + 1]);
            return i + 1;
        }
    }
}