namespace AdminLibrary.DTOs;
using System.ComponentModel.DataAnnotations;

public class RegisterDto 
{   
    [Required]
    public int Id { get; set; }
    
    [Required]
    public string Username { get; set; }
    
    [Required]
    public  string Email { get; set; }
    
    [Required]
    public string Password { get; set; }
    
    [Required]
    public string ConfirmPassword { get; set; }
}