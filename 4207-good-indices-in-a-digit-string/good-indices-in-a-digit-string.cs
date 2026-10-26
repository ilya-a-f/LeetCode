public class Solution {
    public IList<int> GoodIndices(string s) {
        var result = new List<int>();

        for (var index = s.Length - 1; index >= 0; --index) 
            for (int i = index, value = index; i >= 0; --i) {
                if (value % 10 != s[i] - '0') 
                    break;

                if ((value /= 10) == 0) {
                    result.Add(index);

                    break;
                }
            } 

        result.Reverse();

        return result;
    }
}