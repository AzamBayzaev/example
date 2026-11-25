using BazzarOn.Domain.Common;
using BazzarOn.Domain.Enum;
using BazzarOn.Domain.ValueObjects;

namespace BazzarOn.Domain.Entities;

public class User : ISoftDelete
{
    public Guid Id { get; private set; }
    public Username Username { get; private set; }
    public UserRole UserRole { get; private set; }
    public bool IsDeleted { get; set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }
    public DateTime? DeletedAt { get; set; }

    private User()
    {
        Username = null!;
    }

    public User(Guid id, Username username, UserRole role)
    {
        Id = id;
        Username = username;
        UserRole = role;
        IsDeleted = false;
        CreatedAt = DateTime.UtcNow;
    }

    public void UpdateProfile(Username newUsername)
    {
        Username = newUsername;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Delete()
    {
        if (IsDeleted) return;

        IsDeleted = true;
        UpdatedAt = DateTime.UtcNow;
        DeletedAt = DateTime.UtcNow;
    }
    
    public void ChangeRole(UserRole newRole)
    {
        if (UserRole == newRole) return;

        UserRole = newRole;
        UpdatedAt = DateTime.UtcNow;
    }
}