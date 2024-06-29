public class Solution {
    public IList<IList<int>> GetAncestors(int n, int[][] edges) {
         
         List<int>[] adj = new List<int>[n];
         List<IList<int>> ans = new List<IList<int>>();

         for(int i=0; i<n; i++) //initialize adjacency list.
        {
            adj[i] = new List<int>();
            ans.Add(new List<int>());
        }
        for(int i=0; i<edges.Length; i++)
        {
            var edge = edges[i];
            int u = edge[0];
            int v = edge[1];
            adj[u].Add(v);
        }
        for(int i=0; i<n; i++) //iterate over each node.
        {
            bool[] visited = new bool[n]; //reset visited everytime
            dfs(i, visited, adj);
            for(int j=0; j<n; j++)//once dfs is complete
            {
                if(i!=j && visited[j]) //check all the visited nodes.
                {
                    ans[j].Add(i); //add them to the list of current node.
                }
            }
        }
        return ans;
    }

    public void dfs(int i, bool[] visited, List<int>[] adj)
    {
        visited[i] = true;
        foreach(var item in adj[i])
        {
            if(!visited[item])
            dfs(item, visited, adj);
        }
    }
}