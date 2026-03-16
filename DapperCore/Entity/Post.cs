using Azure;

namespace EFP48.DapperCore.Entity
{
    public class Post
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid UserId { get; set; }
        public string Title { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime? DeletedAt { get; set; }

        public override string ToString()
        {
            return $@"
--------------------------------
PostID: {Id}
UserID: {UserId}
Title: {Title}
--------------------------------
";
        }
    }
}
