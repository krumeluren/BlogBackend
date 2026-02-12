namespace Models.Entities;

public class Category {
    public int Id { get; set; }
    public required string Name { get; set; }
    public ICollection<BlogPost> BlogPosts { get; set; } = new List<BlogPost>();
}
