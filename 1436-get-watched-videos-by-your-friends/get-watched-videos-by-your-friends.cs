public class Solution
{
    public IList<string> WatchedVideosByFriends(
        IList<IList<string>> watchedVideos,
        int[][] friends, int id, int level)
    {
        var videos = new Dictionary<string, int>();
        var queue = new Queue<int>();

        var n = watchedVideos.Count;
        var visited = new bool[n];
        visited[id] = true;
        queue.Enqueue(id);

        while (queue.Count > 0 && level --> 0)
        {
            videos.Clear();

            for (var c = queue.Count; c > 0; c--)
            {
                var friend = queue.Dequeue();

                foreach (var next in friends[friend])
                {
                    if (visited[next])
                        continue;
                    
                    foreach (var video in watchedVideos[next])
                        videos[video] = videos.GetValueOrDefault(video) + 1;
                    
                    visited[next] = true;
                    queue.Enqueue(next);
                }
            }
        }

        return videos.OrderBy(kv => (kv.Value, kv.Key)).Select(kv => kv.Key).ToList();
    }
}