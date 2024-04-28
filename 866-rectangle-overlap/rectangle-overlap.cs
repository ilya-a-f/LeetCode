public class Solution
{
    public bool IsRectangleOverlap(int[] rec1, int[] rec2) =>
        IsEdgeOverlap(rec1[0], rec1[2], rec2[0], rec2[2]) &&
        IsEdgeOverlap(rec1[1], rec1[3], rec2[1], rec2[3]);

    public bool IsEdgeOverlap(int begin1, int end1, int begin2, int end2) =>
        begin1 < end2 && begin2 < end1;
}