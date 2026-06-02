using System.Net.Http.Json;
using System.Text.Json;
using BlazorApp_P1.ApiRequest.Model;

namespace BlazorApp_P1.ApiRequest.Services;

public class ApiRequestService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<ApiRequestService> _logger;

    public ApiRequestService(HttpClient httpClient, ILogger<ApiRequestService> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    public async Task<AuthResponse> Login(LoginRequest loginRequest)
    {
        var url = "/api/ControlerToAuth/Authorization";
        try
        {
            var response = await _httpClient.PostAsJsonAsync(url, loginRequest);
            response.EnsureSuccessStatusCode();
            var authResponse = await response.Content.ReadAsStringAsync();

            var result = JsonSerializer.Deserialize<AuthResponse>(authResponse, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            
            return result ?? new AuthResponse();
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            return new AuthResponse { status = false, message = "Ошибка соединения" };
        }
    }
    
    public async Task<RegisterResponse> RegisterAsync(RegisterRequest registerRequest)
    {
        var url = "api/ControlerToAuth/Registration";
        try
        {
            var response = await _httpClient.PostAsJsonAsync(url, registerRequest);
            response.EnsureSuccessStatusCode();
            var responseContent = await response.Content.ReadAsStringAsync();
            
            var result = JsonSerializer.Deserialize<RegisterResponse>(responseContent, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            
            return result ?? new RegisterResponse { status = false, message = "Ошибка соединения" };
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            return new RegisterResponse();
        }
    }

    public async Task<UserResponse> GetAllUser()
    {
        var url = "api/ControllerToAdmin/GetAllUsers";
        try
        {            
            var response = await _httpClient.GetAsync(url).ConfigureAwait(false);
            response.EnsureSuccessStatusCode();
            var responseContent = await response.Content.ReadAsStringAsync().ConfigureAwait(false);

            var userData = JsonSerializer.Deserialize<UserResponse>(responseContent, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            return userData ?? new UserResponse();
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
            return new UserResponse();        
        }
    }

    public async Task<GenreResponse> GetAllGenres()
    {
        var url = "api/ControlerToFilm/GetAllGenres";
        try
        {
            var response = await _httpClient.GetAsync(url).ConfigureAwait(false);
            response.EnsureSuccessStatusCode();
            var responseContent = await response.Content.ReadAsStringAsync().ConfigureAwait(false);

            var userData = JsonSerializer.Deserialize<GenreResponse>(responseContent, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            return userData ?? new GenreResponse();
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }
    
    public async Task<RegisterResponse> CreateUser(RegisterRequest registerRequest)
    {
        var url = "api/ControllerToAdmin/CreateUser";
        try
        {
            var response = await _httpClient.PostAsJsonAsync(url, registerRequest);
            response.EnsureSuccessStatusCode();
            var responseContent = await response.Content.ReadAsStringAsync();
            
            var result = JsonSerializer.Deserialize<RegisterResponse>(responseContent, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            
            return result ?? new RegisterResponse { status = false, message = "Ошибка соединения" };
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            return new RegisterResponse();
        }
    }

    public async Task<RegisterResponse> UpdateUser(EditUser editUser)
    {
        var url = $"api/ControllerToAdmin/ChangeUser?id={editUser.Id}";
        try
        {
            var response = await _httpClient.PutAsJsonAsync(url, editUser);
            response.EnsureSuccessStatusCode();
            var responseContent = await response.Content.ReadAsStringAsync();
            
            var result = JsonSerializer.Deserialize<RegisterResponse>(responseContent, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            return result ?? new RegisterResponse();
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            return new RegisterResponse();
        }
    }

    public async Task<UserResponse> DeleteUser(string id)
    {
        var url = $"api/ControllerToAdmin/DeleteUser?id={id}";
        try
        {
            var response = await _httpClient.DeleteAsync(url);
            response.EnsureSuccessStatusCode();
            var responseContent = await response.Content.ReadAsStringAsync();
            
            var result = JsonSerializer.Deserialize<UserResponse>(responseContent, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            
            return result ?? new UserResponse();
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            return new UserResponse();
        }
    }

    public async Task<ProfileData> GetUserProfile()
    {
        var url = "api/ControllerToUser/GetUserProfile";
        try
        {
            var response = await _httpClient.GetAsync(url);
            response.EnsureSuccessStatusCode();
            var responseContent = await response.Content.ReadAsStringAsync();
            
            var userData = JsonSerializer.Deserialize<ProfileData>(responseContent, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            
            return userData ?? new ProfileData();
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            return new ProfileData();
        }
    }
    
    public async Task<FilmResponse> GetAllFilms()
    {
        var url = "api/ControlerToFilm/GetAllFilms";
        try
        {
            var response = await _httpClient.GetAsync(url);
            response.EnsureSuccessStatusCode();
            
            var responseContent = await response.Content.ReadAsStringAsync();
            
            var result = JsonSerializer.Deserialize<FilmResponse>(responseContent, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            return result ?? new FilmResponse();
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            return new FilmResponse();
        }
    }
    
    public async Task<FilmAddRespons> DeleteFilmById(int filmId)
    {
        var url = "api/ControlerToFilm/DeleteFilm";
        try
        {
            var response = await _httpClient.PostAsJsonAsync(url, filmId);
            response.EnsureSuccessStatusCode();
            
            var responseContent = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<FilmAddRespons>(responseContent, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            return result ?? new FilmAddRespons();
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            return new FilmAddRespons();
        }
    }

    public async Task<FilmAddRespons> EditFilm(FilmShort filmShort)
    {
        var url = "api/ControlerToFilm/UpdateFilm";
        try
        {
            var response = await _httpClient.PostAsJsonAsync(url, filmShort);
            response.EnsureSuccessStatusCode();
            var responseContent = await response.Content.ReadAsStringAsync();
        
            var result = JsonSerializer.Deserialize<FilmAddRespons>(responseContent, 
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        
            return result ?? new FilmAddRespons { Status = false };
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            return new FilmAddRespons();
        }
    }

    public async Task<FilmIdResponse> GetFilmById(int filmId)
    {
        var url = $"api/ControlerToFilm/GetFilmById/{filmId}";
        try
        {
            var response = await _httpClient.GetAsync(url).ConfigureAwait(false);
            response.EnsureSuccessStatusCode();
            
            var responseContent = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
            var result = JsonSerializer.Deserialize<FilmIdResponse>(responseContent, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            return result ?? new FilmIdResponse();
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            return new FilmIdResponse();
        }
    }

    public async Task<FilmAddRespons> CreateNewFilm(FilmShort film)
    {
        var url = "api/ControlerToFilm/CreateNewFilm";
        try
        {
            var response = await _httpClient.PostAsJsonAsync(url, film);
            response.EnsureSuccessStatusCode();
            var responseContent = await response.Content.ReadAsStringAsync();
        
            var result = JsonSerializer.Deserialize<FilmAddRespons>(responseContent, 
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        
            return result ?? new FilmAddRespons { Status = false };
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            return new FilmAddRespons();
        }
    }
}
