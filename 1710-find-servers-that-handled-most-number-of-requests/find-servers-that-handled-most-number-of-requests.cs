public class Solution
{
    public IList<int> BusiestServers(int k, int[] arrival, int[] load)
    {
        var maxRequests = 0;
        var requests = new int[k];
        var result = new List<int>();

        // Fenwick Tree (Binary Indexed Tree) replaces SortedSet<int>.
        // Avoids per-node tree allocations / GC pressure from SortedSet and
        // the temporary TreeSubSet object created by GetViewBetween on every call.
        var bit = new int[k + 1];

        void Update(int server, int delta) // point update, O(log k)
        {
            for (var p = server + 1; p <= k; p += p & (-p))
                bit[p] += delta;
        }

        int Query(int server) // prefix sum over [0, server], O(log k)
        {
            var sum = 0;
            for (var p = server + 1; p > 0; p -= p & (-p))
                sum += bit[p];
            return sum;
        }

        int FindKth(int target) // smallest 0-indexed server whose cumulative free-count == target, O(log k)
        {
            var pos = 0;
            var remaining = target;
            var pw = 1;
            while (pw * 2 <= k) pw *= 2;
            for (; pw > 0; pw >>= 1)
            {
                var next = pos + pw;
                if (next <= k && bit[next] < remaining)
                {
                    pos = next;
                    remaining -= bit[next];
                }
            }
            return pos;
        }

        // initialize all servers as free, O(k log k)
        for (var s = 0; s < k; s++)
            Update(s, 1);

        var busyServers = new PriorityQueue<int, int>();

        for (var i = 0; i < arrival.Length; i++)
        {
            var now = arrival[i];

            while (busyServers.TryPeek(out var freedServer, out var end) && end <= now)
            {
                busyServers.Dequeue();
                Update(freedServer, 1); // mark server free again
            }

            var x = i % k;
            var prefix = x == 0 ? 0 : Query(x - 1); // free servers strictly before x
            var total = Query(k - 1);               // total free servers

            if (total == 0)
                continue; // all servers busy, request dropped

            // find first free server at/after x, else wrap around to smallest free server
            var server = total > prefix ? FindKth(prefix + 1) : FindKth(1);

            requests[server] += 1;
            Update(server, -1); // mark as busy
            busyServers.Enqueue(server, now + load[i]);

            if (maxRequests < requests[server])
            {
                maxRequests = requests[server];
                result.Clear();
            }

            if (maxRequests == requests[server])
                result.Add(server);
        }

        return result;
    }
}