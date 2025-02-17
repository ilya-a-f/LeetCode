public class Solution
{
    public int NumTilePossibilities(string tiles)
    {
        var result = new HashSet<string>();
        var buffer = new StringBuilder(tiles.Length);
        var picked = new bool[tiles.Length + 1];
        Search(0);
        return result.Count;

        void Search(int index)
        {
            if (index > 0)
                result.Add(buffer.ToString());
            
            if (index == tiles.Length)
                return;
            
            for (var i = 0; i < tiles.Length; i++)
            {
                if (!picked[i])
                {
                    picked[i] = true;
                    buffer.Append(tiles[i]);
                    Search(index + 1);
                    picked[i] = false;
                    buffer.Length -= 1;
                }
            }
        }
    }
}