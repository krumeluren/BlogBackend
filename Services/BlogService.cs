using Microsoft.EntityFrameworkCore;
using Models.DTOs;
using Models.Entities;
using Repository.Data;
namespace Services;

public class BlogService {
    private readonly RepositoryContext _context;

    public BlogService (RepositoryContext context) {
        _context = context;
    }

    public async Task<PostResponseDto> CreatePostAsync (int userId, CreatePostDto dto) {
        // Handle Categories (Find existing or create new)
        var categories = new List<Category>();
        foreach(var catName in dto.Categories) {
            var existing = await _context.Categories.FirstOrDefaultAsync(c => c.Name == catName);
            if(existing != null)
                categories.Add(existing);
            else
                categories.Add(new Category { Name = catName });
        }

        var post = new BlogPost {
            UserId = userId,
            Title = dto.Title,
            Text = dto.Text,
            Categories = categories
        };

        _context.BlogPosts.Add(post);
        await _context.SaveChangesAsync();

        // Eager load user for response
        await _context.Entry(post).Reference(p => p.User).LoadAsync();

        return MapToDto(post);
    }

    public async Task<PostResponseDto?> GetPostByIdAsync (int id) {
        var post = await _context.BlogPosts
            .Include(p => p.User)
            .Include(p => p.Categories)
            .Include(p => p.Comments).ThenInclude(c => c.User)
            .FirstOrDefaultAsync(p => p.Id == id);

        return post == null ? null : MapToDto(post);
    }

    public async Task<List<PostResponseDto>> SearchPostsAsync (string? title, string? category, bool exactCategoryMatch) {
        var query = _context.BlogPosts
            .Include(p => p.User)
            .Include(p => p.Categories)
            .Include(p => p.Comments).ThenInclude(c => c.User)
            .AsQueryable();

        if(!string.IsNullOrWhiteSpace(title)) {
            query = query.Where(p => p.Title.Contains(title));
        }

        // Category search
        if(!string.IsNullOrWhiteSpace(category)) {

            if(exactCategoryMatch) {
                // Exact match: "Tech" matches only "Tech"
                query = query.Where(p => p.Categories.Any(c => c.Name == category));
            } else {
                query = query.Where(p => p.Categories.Any(c => c.Name.Contains(category)));
            }
        }

        var posts = await query.ToListAsync();
        return posts.Select(MapToDto).ToList();
    }

    public async Task<bool> UpdatePostAsync (int userId, int postId, UpdatePostDto dto) {
        var post = await _context.BlogPosts.Include(p => p.Categories)
                                           .FirstOrDefaultAsync(p => p.Id == postId);

        if(post == null || post.UserId != userId)
            return false;

        post.Title = dto.Title;
        post.Text = dto.Text;

        // Update Categories (Clear and re-add)
        post.Categories.Clear();
        foreach(var catName in dto.Categories) {
            var existing = await _context.Categories.FirstOrDefaultAsync(c => c.Name == catName);
            post.Categories.Add(existing ?? new Category { Name = catName });
        }

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeletePostAsync (int userId, int postId) {
        var post = await _context.BlogPosts.FindAsync(postId);
        if(post == null || post.UserId != userId)
            return false;

        _context.BlogPosts.Remove(post);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<CommentResponseDto> AddCommentAsync (int userId, int postId, string text) {
        var post = await _context.BlogPosts.FindAsync(postId);
        if(post == null)
            throw new KeyNotFoundException("Post not found");

        if(post.UserId == userId)
            throw new InvalidOperationException("Cannot comment on your own post.");

        var comment = new Comment {
            BlogPostId = postId,
            UserId = userId,
            Text = text
        };

        _context.Comments.Add(comment);
        await _context.SaveChangesAsync();

        // Load user info for return
        await _context.Entry(comment).Reference(c => c.User).LoadAsync();

        return new CommentResponseDto(comment.Id, comment.Text, comment.User.Username, comment.CreatedAt);
    }

    private static PostResponseDto MapToDto (BlogPost post) {
        return new PostResponseDto(
            post.Id,
            post.Title,
            post.Text,
            post.CreatedAt,
            post.User.Username,
            post.Categories.Select(c => c.Name).ToList(),
            post.Comments.Select(c => new CommentResponseDto(c.Id, c.Text, c.User.Username, c.CreatedAt)).ToList()
        );
    }
}