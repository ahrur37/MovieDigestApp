using Microsoft.JSInterop;

namespace BlazorApp_P1.ApiRequest.Services;

public class AuthStateService
{
    private readonly IJSRuntime _jsRuntime;
    public event Action? OnAuthStateChanged;

    public bool IsAuthenticated { get; private set; } 
    public int? RoleId { get; private set; } 

    public AuthStateService(IJSRuntime jsRuntime)
    {
        _jsRuntime = jsRuntime;
    }

    public async Task InitializeAsync()
    {
        var roleId = await _jsRuntime.InvokeAsync<string>("sessionStorage.getItem", "user_role");

        IsAuthenticated = !string.IsNullOrEmpty(roleId);
        RoleId = !string.IsNullOrEmpty(roleId) ? int.Parse(roleId) : null;
    }

    public async Task SetAuthState(int roleId)
    {
        RoleId = roleId;
        IsAuthenticated = true;

        await _jsRuntime.InvokeVoidAsync("sessionStorage.setItem", "user_role", roleId.ToString());
        
        OnAuthStateChanged?.Invoke();
    }
    
    public async Task Logout()
    {
        RoleId = null;
        IsAuthenticated = false;

        await _jsRuntime.InvokeVoidAsync("sessionStorage.removeItem", "user_role");

        OnAuthStateChanged?.Invoke();
    }
    
    public bool IsAdmin => RoleId == 2;
}