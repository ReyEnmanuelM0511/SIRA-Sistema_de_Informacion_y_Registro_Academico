
using System.Net.Http.Json;
using SIRA.Data.Models;

namespace SIRA.Services.HttpServices;

public class EstudiantesHttpServices
{
    private readonly HttpClient _http;

    public EstudiantesHttpServices(HttpClient http)
    {
        _http = http;
    }

    public async Task<List<Estudiantes>> GETestudiantesAsync()
    {
        try
        {
            var estudiantes = await _http.GetFromJsonAsync<List<Estudiantes>>(
                "api/Estudiantes"
            );

            return estudiantes ?? new List<Estudiantes>();
        }
        catch (HttpRequestException)
        {
            return new List<Estudiantes>();
        }
    }

    // GET: Obtener un estudiante por ID
    public async Task<Estudiantes?> GETestudianteAsync(int id)
    {
        try
        {
            return await _http.GetFromJsonAsync<Estudiantes>(
                $"api/Estudiantes/{id}"
            );
        }
        catch (HttpRequestException)
        {
            return null;
        }
    }

    public async Task<bool> POSTestudianteAsync(Estudiantes estudiante)
    {
        using var respuesta = await _http.PostAsJsonAsync(
            "api/Estudiantes",
            estudiante
        );

        return respuesta.IsSuccessStatusCode;
    }

    public async Task<bool> POTestudianteAsync(Estudiantes estudiante)
    {
        using var respuesta = await _http.PutAsJsonAsync(
            $"api/Estudiantes/{estudiante.EstudianteId}",
            estudiante
        );

        return respuesta.IsSuccessStatusCode;
    }

    public async Task<bool> DELETEestudianteAsync(int id)
    {
        using var respuesta = await _http.DeleteAsync(
            $"api/Estudiantes/{id}"
        );

        return respuesta.IsSuccessStatusCode;
    }
}

