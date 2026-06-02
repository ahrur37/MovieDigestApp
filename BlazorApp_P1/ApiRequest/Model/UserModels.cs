namespace BlazorApp_P1.ApiRequest.Model;

public class UserShort
{
    public int id_user { get; set; }
    public string email { get; set; }
    public string name { get; set; }
    public string description { get; set; } 
    public int id_role { get; set; }
    public string role_name { get; set; }
}

public class UserResponse
{
    public List<UserShort> data { get; set; }
    public bool status { get; set; }
}

public class ProfileShort
{
    public string Email { get; set; } 
    public string Name { get; set; }
    public string Description { get; set; }
    public string Password { get; set; }
}

public class ProfileData
{
    public bool Status { get; set; }
    public string Message { get; set; }
    
    public string Email { get; set; } 
    public string Name { get; set; }
    public string Description { get; set; }
    public string Password { get; set; }
}

public class EditUser
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public string Email { get; set; }
    public string Password { get; set; }
}

public class EditUserRespons
{
    public bool Status { get; set; }
    public string Message { get; set; } 
}