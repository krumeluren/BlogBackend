namespace Models.DTOs;

public record RegisterDto (string Username, string Email, string Password);
public record LoginDto (string Username, string Password);
public record AuthResponseDto (int UserId, string Token, string Username);

// User
public record UserUpdateDto (string Email, string? Password);

// Blog Post
public record CreatePostDto (string Title, string Text, List<string> Categories);
public record UpdatePostDto (string Title, string Text, List<string> Categories);

public record PostResponseDto (
    int Id,
    string Title,
    string Text,
    DateTime CreatedAt,
    string AuthorName,
    List<string> Categories,
    List<CommentResponseDto> Comments
);

// Comment
public record CreateCommentDto (string Text);
public record CommentResponseDto (int Id, string Text, string AuthorName, DateTime CreatedAt);