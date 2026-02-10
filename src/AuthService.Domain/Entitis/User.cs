using System.ComponentModel.DataAnnotations;

namespace AuthService.Domain.Entitis
{
    public class User
    {
        [Key]
        [MaxLength(16)]
        public string Id {get; set; }
    
    [Required(ErrorMessage = "El nombre es obligatorio")]
    [MaxLength(25)]
        public string Name {get; set; } = string.Empty;
    
    [Required(ErrorMessage = "El apellido es obligatorio")]
    [MaxLength(25)]
        public string SurName {get; set; } = string.Empty;
    
    [Required]
    [MaxLength(50)]
        public string UserName {get; set; } = string.Empty;
    
    [Required]
    [EmailAddress]
        public string Email {get; set; } = string.Empty;
    
    [Required]
    [MaxLength(255)]
        public string Password {get; set; } = string.Empty;
    
    [Required]
    [MaxLength(25)]
        public string Status {get; set; } = true;
    
    [Required]
        public DateTime CreatedAt {get; set; }
    
    [Required]
        public DateTime UpdatedAt {get; set; }
    
    // Relaciones de navegacion solo dentro del codigo
    //esto no altera la base de datos
        public UserProfile Profile {get; set; } = null!;  
        public ICollection<UserRole> UserRoles {get; set; } = [];
        public UserEmail UserEmail {get; set; } = null!;
        public UserPasswordReset UserPasswordReset {get; set; } = null!;
    }
}
