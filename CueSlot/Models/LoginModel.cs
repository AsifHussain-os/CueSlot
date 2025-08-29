//using System.ComponentModel.DataAnnotations;

//namespace CueSlot.Models;

//// Models
//public class LoginModel
//{
//    [Required(ErrorMessage = "Email is required")]
//    [EmailAddress(ErrorMessage = "Please enter a valid email address")]
//    public string Email { get; set; } = string.Empty;

//    [Required(ErrorMessage = "Password is required")]
//    [MinLength(6, ErrorMessage = "Password must be at least 6 characters")]
//    public string Password { get; set; } = string.Empty;

//    public bool RememberMe { get; set; } = false;
//}

//public class LoginResult
//{
//    public bool IsSuccess { get; set; }
//    public string? Token { get; set; }
//    public string? ErrorMessage { get; set; }
//    public User? User { get; set; }
//}

//public class User
//{
//    public string Email { get; set; } = string.Empty;
//    public string Name { get; set; } = string.Empty;
//    public string? ProfileImage { get; set; }
//}