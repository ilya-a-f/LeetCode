public class Solution {
    public int[] CountPairsOfConnectableServers(int[][] edges, int signalSpeed) {
        var n = edges.Length + 1;
        if (n == 2) return new int[2] {0, 0};
        // build adj 
        var adj = new List<(int neighbor, int weight)>[n];
        for(int i = 0; i < n ; i++) {
            adj[i] =  new List<(int,int)>();
        }

        foreach(var edge in edges) {
            var n1 = edge[0];
            var n2 = edge[1];
            var w = edge[2];
            adj[n1].Add((n2, w));
            adj[n2].Add((n1, w));
        }

        var result = new int[n];
        for(int i = 0; i < n ; i++) {
            
            if(adj[i].Count == 1) {
                result[i] = 0;
                continue;
            }
            //for each of its neighbor, 
            //do recursive dfs to find a server depth of %signalSpeed = 0
            
            var connections = new int[adj[i].Count];
            var stack = new Stack<(int node, int runningTotal)>();
            var visited = new int[n];
            for(int neighborCount  = 0; neighborCount < adj[i].Count; neighborCount++) {
                var c = 0;
                (int nei, int weight) = adj[i][neighborCount];
                stack.Push((nei, weight ));
                while (stack.Count > 0) {
                    (int node, int runningTotal) = stack.Pop();
                    visited[node] = 1;
                    if(runningTotal % signalSpeed == 0) {c++;}
                    // Console.WriteLine($" i {i} node {node} c {c}");
                    foreach( (int neigh,int wei) in adj[node]) {
                        if(visited[neigh] == 0 && neigh != i)
                            stack.Push((neigh, runningTotal + wei ));
                    }
                }
                connections[neighborCount] = c;
            }

            var res = 0;
            for(int k = 0; k< connections.Length; k++) {
                for(int l = k+1; l< connections.Length; l++) {
                    res+= connections[k] * connections[l];
                }
            }

            result[i] = res ;
        }

        return result;

        // build indegree
        // foreach indegree == 1 push its neighbor to queue
        // maintained visited. 
        // if a node is popped: for all its neighbors check if 2 of his 
        //neighbors has % signalSpeed 
        //among its neighbors push all the ones with indegree =1 with list 
        // of possible combiinations 
        //
        
    }
}