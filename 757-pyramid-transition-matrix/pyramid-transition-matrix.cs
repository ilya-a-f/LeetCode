public class Solution
{
    public bool PyramidTransition(string bottom, IList<string> allowed)
    {
        var pyramid = BuildPyramidArr();
        var allowedDict = BuildAllowedDict();
        return TryColorizePyramid(row: 1, block: 0);

        bool TryColorizePyramid(int row, int block)
        {
            if (row == bottom.Length)
                return true;

            var left = pyramid[row - 1][block];
            var right = pyramid[row - 1][block + 1];
            var key = (left, right);

            if (!allowedDict.TryGetValue(key, out var candidates))
                return false;

            var rowLength = pyramid[row].Length;
            var nextBlock = (block + 1) % rowLength;
            var nextRow = nextBlock == 0 ? row + 1 : row;

            foreach (var candidate in candidates)
            {
                pyramid[row][block] = candidate;

                if (TryColorizePyramid(nextRow, nextBlock))
                    return true;
            }

            return false;
        }

        char[][] BuildPyramidArr()
        {
            var n = bottom.Length;
            var arr = new char[n][];
            arr[0] = bottom.ToCharArray();

            for (var i = 1; i < bottom.Length; i++)
                arr[i] = new char[bottom.Length - i];

            return arr;
        }

        Dictionary<(char, char), List<char>> BuildAllowedDict()
        {
            var dict = new Dictionary<(char, char), List<char>>();

            foreach (var pattern in allowed)
            {
                var key = (pattern[0], pattern[1]);

                if (!dict.TryGetValue(key, out var list))
                    dict[key] = list = new();

                list.Add(pattern[2]);
            }

            return dict;
        }
    }
}