public class Solution {
    public int CountPalindromicSubsequence(string s) {
        int res =0;
        for(int i=0; i<26; i++){
            var firstChar = (char)('a'+i);
            var idx1 = s.IndexOf(firstChar, 0);
            if( idx1!= -1){
                for(int j=0; j<26;j++){
                    var secondeChar = (char)('a'+j);
                    var idx2 = s.IndexOf(secondeChar, idx1+1);
                    if(idx2!=-1){
                        var idx3 = s.IndexOf(firstChar, idx2+1);
                        if(idx3 != -1){
                            res++;
                        }
                    }
                }                
            }
        }
        return res;
    }
}