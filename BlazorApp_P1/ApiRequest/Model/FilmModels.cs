namespace BlazorApp_P1.ApiRequest.Model;


public class FilmShort
{
    public int IdFilms { get; set; }
    public string NameFilm { get; set; }
    public string DescriptionFilm { get; set; }
    public DateOnly DateFilm { get; set; }
    public int Rating { get; set; }
    public string ImageFilm { get; set; }
    public int idGenre { get; set; }
    public string GenreName { get; set; }
}

public class FilmResponse
{
    public bool Status { get; set; }
    public List<FilmShort> Data { get; set; }
    public string Message { get; set; }
}

public class FilmIdResponse
{
    public bool Status { get; set; }
    public FilmShort Data { get; set; }
    public string Message { get; set; }
}

public class FilmAddRespons
{
    public bool Status { get; set; }
    public string Message { get; set; }
}
public class FilmSingleResponse
{
    public bool Status { get; set; }
    public string Message { get; set; }
    public FilmShort? Data { get; set; }  
}

public class GenreShort
{
    public int IdGenre { get; set; }
    public string NameGenre { get; set; }
}

public class GenreResponse
{
    public bool Status { get; set; }
    public List<GenreShort> Data { get; set; }
    public string Message { get; set; }
}