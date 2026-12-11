using System.Text.Json;
using AstroCadet.Models;
using Microsoft.JSInterop;

namespace AstroCadet.Services;

/// <summary>
/// Service de persistance locale (localStorage) pour sauvegarder et restaurer le JoueurState.
/// </summary>
public class StorageService
{
    private const string StorageKey = "astrocadet_joueur_state_v1";
    private readonly IJSRuntime _jsRuntime;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    public StorageService(IJSRuntime jsRuntime)
    {
        _jsRuntime = jsRuntime;
    }

    public async Task SauvegarderAsync(JoueurState state)
    {
        try
        {
            var json = JsonSerializer.Serialize(state, JsonOptions);
            await _jsRuntime.InvokeVoidAsync("localStorage.setItem", StorageKey, json);
        }
        catch (Exception ex) when (ex is JSException or JSDisconnectedException or InvalidOperationException or TaskCanceledException)
        {
            // Ignorer si le navigateur ou le circuit n'est pas disponible
        }
    }

    public async Task<JoueurState?> ChargerAsync()
    {
        try
        {
            var json = await _jsRuntime.InvokeAsync<string?>("localStorage.getItem", StorageKey);
            if (string.IsNullOrWhiteSpace(json))
            {
                return null;
            }

            return JsonSerializer.Deserialize<JoueurState>(json, JsonOptions);
        }
        catch (Exception ex) when (ex is JSException or JSDisconnectedException or InvalidOperationException or TaskCanceledException or JsonException)
        {
            return null;
        }
    }

    public async Task EffacerAsync()
    {
        try
        {
            await _jsRuntime.InvokeVoidAsync("localStorage.removeItem", StorageKey);
        }
        catch (Exception ex) when (ex is JSException or JSDisconnectedException or InvalidOperationException or TaskCanceledException)
        {
            // Ignorer si indisponible
        }
    }
}
