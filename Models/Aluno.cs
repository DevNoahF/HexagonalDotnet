using System.ComponentModel.DataAnnotations;

namespace Hexagonal.Models;

public class Aluno
{
    [Key]
    public Guid Id { get; set; }
    
    [Required]
    [MaxLength(50)]
    [MinLength(2)]
    public String FirstName { get; set; }
    
    [Required]
    [MaxLength(50)]
    [MinLength(3)]
    public String LastName { get; set; }
    
    [Required]
    [MaxLength(255)]
    [EmailAddress]
    public String Email { get; set; }
    
    [Required]
    [MaxLength(8)]
    [MinLength(8)]
    public String Matricula { get; set; }
    
    [Required]
    public DateTime BirthDate { get; set; }
    
    [Required]
    public DateTime CreatedAt { get; set; }
    
    public DateTime? UpdatedAt { get; set; }
    
}