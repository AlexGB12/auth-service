using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace AuthService.Domain.Entitis;
public class UserEmail
{
    [Key]
    [MaxLength(16)]
    public string Id {get; set;} = string.Empty;

    [Required]
    [MaxLength(16)]
    public string UserId {get; set;} = string.Empty;

    [Required]
    [MaxLength(256)]
    public string EmailVerified {get; set;} = string.Empty;

    [MaxLength(256)]
    public string EmailVerificationToken {get; set;} = string.Empty;

    [MaxLength(256)]
    public string EmailVerificationTokenExpiry {get; set;} = string.Empty;

    [Required]
    public User User {get; set;} = null!;
}