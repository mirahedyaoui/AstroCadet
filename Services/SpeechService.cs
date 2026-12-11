using Microsoft.JSInterop;

namespace AstroCadet.Services;

/// <summary>
/// Service de synthèse vocale en français basé sur l'API Web speechSynthesis,
/// avec auto-ducking synchronisé de la musique de fond.
/// </summary>
public sealed class SpeechService : IAsyncDisposable
{
    private readonly IJSRuntime _jsRuntime;
    private DotNetObjectReference<SpeechService>? _dotNetRef;

    public bool EstEnLecture { get; private set; }

    public event Action? OnStateChanged;

    public SpeechService(IJSRuntime jsRuntime)
    {
        _jsRuntime = jsRuntime;
    }

    /// <summary>
    /// Baisse la musique de fond puis lit le texte à voix haute en français (rate = 0.95).
    /// </summary>
    public async Task ParlerAsync(string texte)
    {
        if (string.IsNullOrWhiteSpace(texte))
        {
            return;
        }

        _dotNetRef ??= DotNetObjectReference.Create(this);
        EstEnLecture = true;
        OnStateChanged?.Invoke();

        await DuckMusicAsync();

        try
        {
            var lance = await _jsRuntime.InvokeAsync<bool>("astroSpeech.parler", texte, _dotNetRef);
            if (!lance)
            {
                EstEnLecture = false;
                OnStateChanged?.Invoke();
                await UnduckMusicAsync();
            }
        }
        catch (Exception ex) when (ex is JSException or JSDisconnectedException or InvalidOperationException or TaskCanceledException)
        {
            EstEnLecture = false;
            OnStateChanged?.Invoke();
            await UnduckMusicAsync();
        }
    }

    /// <summary>
    /// Stoppe immédiatement la voix et remonte la musique de fond.
    /// </summary>
    public async Task ArreterAsync()
    {
        EstEnLecture = false;
        OnStateChanged?.Invoke();

        try
        {
            await _jsRuntime.InvokeVoidAsync("astroSpeech.arreter");
        }
        catch (Exception ex) when (ex is JSException or JSDisconnectedException or InvalidOperationException or TaskCanceledException)
        {
            // Circuit déjà déconnecté ou indisponible
        }

        await UnduckMusicAsync();
    }

    [JSInvokable]
    public async Task NotifierFinLecture()
    {
        EstEnLecture = false;
        OnStateChanged?.Invoke();
        await UnduckMusicAsync();
    }

    private async Task DuckMusicAsync()
    {
        try
        {
            await _jsRuntime.InvokeVoidAsync("spaceAudio.duckMusic");
        }
        catch (Exception ex) when (ex is JSException or JSDisconnectedException or InvalidOperationException or TaskCanceledException)
        {
            // Ignorer si indisponible
        }
    }

    private async Task UnduckMusicAsync()
    {
        try
        {
            await _jsRuntime.InvokeVoidAsync("spaceAudio.unduckMusic");
        }
        catch (Exception ex) when (ex is JSException or JSDisconnectedException or InvalidOperationException or TaskCanceledException)
        {
            // Ignorer si indisponible
        }
    }

    public async ValueTask DisposeAsync()
    {
        await ArreterAsync();
        _dotNetRef?.Dispose();
        _dotNetRef = null;
    }
}
