public class Solution
{
    public int CountWords(string[] words1, string[] words2) =>
    (
        from word1 in words1
        group word1 by word1 into g
        where g.Count() == 1
        let word1 = g.Key
        join word2 in words2
            on word1 equals word2 into gr
        where gr.Count() == 1
        select gr
    ).Count();
}