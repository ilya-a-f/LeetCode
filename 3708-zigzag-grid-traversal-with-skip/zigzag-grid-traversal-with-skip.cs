public class Solution {
    public IList<int> ZigzagTraversal(int[][] grid) {
        for (var i = 1; i < grid.Length; i += 2)
            Array.Reverse(grid[i]);
        
        return grid.SelectMany(row => row).Where((_, i) => i % 2 == 0).ToList();  

    }
}