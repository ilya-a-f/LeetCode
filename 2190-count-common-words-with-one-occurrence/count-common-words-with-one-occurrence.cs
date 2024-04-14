public class Solution
{
    public int CountWords(string[] words1, string[] words2) =>
    (
        from word1 in words1.GroupBy(w => w).Where(g => g.Count() == 1).Select(g => g.Key)
        join word2 in words2.GroupBy(w => w).Where(g => g.Count() == 1).Select(g => g.Key)
            on word1 equals word2 into gr
        where gr.Count() == 1
        select word1
    ).Count();
}