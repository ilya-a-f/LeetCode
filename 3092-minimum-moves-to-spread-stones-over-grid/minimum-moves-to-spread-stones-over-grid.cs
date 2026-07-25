public class Solution {
    public int MinimumMoves(int[][] grid) {
        var empty = new List<int[]>();
        var excess = new List<int[]>();
        int res = int.MaxValue;

        for(int i=0;i<grid.Length;i++){
            for(int j=0;j<grid[0].Length;j++){
                if(grid[i][j] == 0) empty.Add(new int[]{i,j});
                else if(grid[i][j] > 1) excess.Add(new int[]{i,j});
            }
        }

        Recurse(0,0);
        return res;

        void Recurse(int ind, int moves){
            if(moves >= res) return;
            if(ind == empty.Count){
                res = moves;
                return;
            }

            int r1 = empty[ind][0];
            int c1 = empty[ind][1];

            foreach(var p2 in excess){
                int r2 = p2[0], c2 = p2[1];
                if(grid[r2][c2] == 1) continue;

                grid[r2][c2] -= 1;
                int d = Math.Abs(r1-r2) + Math.Abs(c1-c2);

                Recurse(ind+1, moves+d);
                grid[r2][c2] += 1;
            }
        }
    }
}