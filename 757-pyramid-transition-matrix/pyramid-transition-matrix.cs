public class Solution
{
    public bool PyramidTransition(string bottom, IList<string> allowed)
    {
        var allowedDict = BuildAllowedDict();
        var pyramid = BuildPyramidArr();
        return Search(row: 1, block: 0);

        bool Search(int row, int block)
        {
            if (row == bottom.Length)
                return true;

            var left = pyramid[row - 1][block];
            var right = pyramid[row - 1][block + 1];
            var key = (left, right);

            if (!allowedDict.TryGetValue(key, out var candidates))
                return false;

            foreach (var candidate in candidates)
            {
                pyramid[row][block] = candidate;
                var rowLength = pyramid[row].Length;
                var nextBlock = (block + 1) % rowLength;
                var nextRow = nextBlock == 0 ? row + 1 : row;

                if (Search(nextRow, nextBlock))
                    return true;
            }

            return false;
        }

        Dictionary<(char, char), List<char>> BuildAllowedDict()
        {
            var dict = new Dictionary<(char, char), List<char>>();

            foreach (var str in allowed)
            {
                var key = (str[0], str[1]);

                if (!dict.TryGetValue(key, out var list))
                    dict[key] = list = new();

                list.Add(str[2]);
            }

            return dict;
        }

        char[][] BuildPyramidArr()
        {
            var arr = new char[bottom.Length][];
            arr[0] = bottom.ToCharArray();

            for (var i = 1; i < bottom.Length; i++)
                arr[i] = new char[bottom.Length - i];

            return arr;
        }
    }
}