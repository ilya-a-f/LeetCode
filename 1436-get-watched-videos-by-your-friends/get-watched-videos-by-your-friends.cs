public class Solution
{
    public IList<string> WatchedVideosByFriends(
        IList<IList<string>> watchedVideos,
        int[][] friends, int id, int level)
    {
        var videos = new Dictionary<string, int>();
        var queue = new Queue<int>();
        queue.Enqueue(id);

        var n = watchedVideos.Count;
        var visited = new bool[n];
        visited[id] = true;

        while (level --> 0 && queue.Count > 0)
        {
            for (var c = queue.Count; c > 0; c--)
            {
                var friend = queue.Dequeue();

                foreach (var next in friends[friend])
                {
                    if (visited[next])
                        continue;

                    visited[next] = true;
                    queue.Enqueue(next);

                    if (level != 0)
                        continue;

                    foreach (var video in watchedVideos[next])
                        videos[video] = videos.GetValueOrDefault(video) + 1;
                }
            }
        }

        return videos.Keys.OrderBy(k => videos[k]).ThenBy(k => k).ToList();
    }
}