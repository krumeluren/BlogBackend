namespace Models.Entities;

public class BlogPost {
    public int Id { get; set; }
    public required string Title { get; set; }
    public required string Text { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Foreign Key
    public int UserId { get; set; }
    public User User { get; set; } = null!;

    public ICollection<Category> Categories { get; set; } = new List<Category>();
    public ICollection<Comment> Comments { get; set; } = new List<Comment>();
}
