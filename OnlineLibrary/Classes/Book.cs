namespace OnlineLibrary.Models
{
    public class Book
    {
        public int Id { get; set; } 
        public string Title { get; set; }
        public string Author { get; set; }
        public string Cover { get; set; }
        public string Description { get; set; }
        public string FullDescription { get; set; }
        public string FilePath { get; set; }
    }
}
