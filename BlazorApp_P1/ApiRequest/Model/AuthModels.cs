namespace BlazorApp_P1.ApiRequest.Model;

public class LoginRequest
{
    public string Email { get; set; }
    public string Password { get; set; }
}

public class AuthResponse
{
    public bool status { get; set; } 
    public string message { get; set; } 
    public int userId  { get; set; }
    public string role { get; set; }
}

public class RegisterRequest
{
    public string Name { get; set; }
    public string Email { get; set; }
    public string Description { get; set; }
    public string Login { get; set; }
    public string Password { get; set; }
}

public class RegisterResponse
{
    public bool status { get; set; } 
    public string message { get; set; } 
}