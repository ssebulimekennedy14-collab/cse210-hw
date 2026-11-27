namespace YouTubeVideos
{
    public class Program
    {
        public static void Main(string[] args)
        {
            // Create videos and add comments to each one.
            Video video1 = new Video("Learning C# Classes", "Code Academy", 720);
            video1.AddComment(new Comment("Alice", "This explanation made classes easy to understand."));
            video1.AddComment(new Comment("Brian", "Great examples. Thank you!"));
            video1.AddComment(new Comment("Carol", "I learned a lot from this video."));

            Video video2 = new Video("Top 10 Travel Destinations", "Explore the World", 945);
            video2.AddComment(new Comment("David", "I would love to visit Japan."));
            video2.AddComment(new Comment("Esther", "The scenery is beautiful."));
            video2.AddComment(new Comment("Frank", "Please make a part two!"));

            Video video3 = new Video("Healthy Meals on a Budget", "Everyday Cooking", 630);
            video3.AddComment(new Comment("Grace", "These recipes look delicious."));
            video3.AddComment(new Comment("Henry", "Very useful tips for students."));
            video3.AddComment(new Comment("Irene", "I tried the first recipe and loved it."));

            // Store all videos in a list.
            List<Video> videos = new List<Video> { video1, video2, video3 };

            // Display each video's information and all of its comments.
            foreach (Video video in videos)
            {
                Console.WriteLine("========================================");
                Console.WriteLine($"Title: {video.GetTitle()}");
                Console.WriteLine($"Author: {video.GetAuthor()}");
                Console.WriteLine($"Length: {video.GetLength()} seconds");
                Console.WriteLine($"Number of comments: {video.GetCommentCount()}");
                Console.WriteLine("Comments:");

                foreach (Comment comment in video.GetComments())
                {
                    Console.WriteLine($"- {comment.GetCommenterName()}: {comment.GetText()}");
                }

                Console.WriteLine();
            }
        }
    }
}
