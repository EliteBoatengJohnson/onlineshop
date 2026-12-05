using Microsoft.AspNetCore.Identity;

namespace BagsStore.Infrastructure.Persistence;

/// <summary> Back-offce
public class AdminUser : IdentityUser<Guid>
{
    public string FullName {get; set;} ="";
    public bool IsActive {get; set;} = true;
    public DateTimeOffset? LastLoginAt {get; set;}

}
