namespace Models.Entities;

public class Comment {
    public int Id { get; set; }
    public required string Text { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public int UserId { get; set; }
    public User User { get; set; } = null!;

    public int BlogPostId { get; set; }
    public BlogPost BlogPost { get; set; } = null!;
}