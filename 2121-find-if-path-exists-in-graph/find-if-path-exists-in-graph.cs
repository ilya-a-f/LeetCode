public class Solution {

    public bool ValidPath(int n, int[][] edges, int source, int destination) {
        if(source == destination)
            return true;
        else
            return bfs(source, n, destination, edges);
        
    }
    bool bfs(int source, int V, int destination, int[][] edges)
    {
        bool[] visited= new bool[V];
        // formulating adjacency list rep. of graph
        List<int>[] adj = new List<int>[V];
        for(int i=0; i<V; i++)
        {
            adj[i] = new List<int>();
        }
        foreach(var edge in edges)
        {
            int x=edge[0], y= edge[1];
            adj[x].Add(y);
            adj[y].Add(x);
        }

        Queue<int> q =new Queue<int>();
        for(int i=0; i<V; i++)
        {
            visited[i]= false;
        }
        visited[source]=true;
        q.Enqueue(source);
        while(q.Count>0)
        {
            int u=q.Dequeue();                        
            foreach(int v in adj[u])
            {
                if(!visited[v])
                {
                    visited[v]=true;
                    if(v==destination)
                    {
                        return true;
                    }
                    else
                    {
                        q.Enqueue(v);
                    }
                }

            }

        }

        // at this position, the destination couldn't be reached
        return false;
            
    }
}