using Sustem.ComponentModel.DataAnnotations;

namespace AuthService.Domain.Entitis;

public class Role
{
    [Key]
    [MaxLencth(16)]
    public string Id{get; set;}
    
    [Required]
    [MaxLength(50)]
    public string Name {get; set;}
    
    [Required]
    [MaxLength(255)]
    public string Description {get; set;}
    
    public ICollection<UserRole> UserRoles{get; set;}

}