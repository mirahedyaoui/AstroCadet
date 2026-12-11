using Microsoft.JSInterop;

namespace AstroCadet.Services;

/// <summary>
/// Service d'effets sonores spatiaux synthétisés via la Web Audio API (zéro fichier externe).
/// </summary>
public class SoundEffectsService
{
    private readonly IJSRuntime _jsRuntime;

    /// <summary>
    /// Indique si les bruitages sont coupés (false par défaut : son activé).
    /// </summary>
    public bool IsMuted { get; private set; }

    public event Action? OnChange;

    public SoundEffectsService(IJSRuntime jsRuntime)
    {
        _jsRuntime = jsRuntime;
    }

    public Task PlayClickAsync() => InvokeAudioAsync("spaceAudio.playClick");

    public Task PlayJetpackAsync() => InvokeAudioAsync("spaceAudio.playJetpack");

    public Task PlaySuccessAsync() => InvokeAudioAsync("spaceAudio.playSuccess");

    public Task PlayErrorAsync() => InvokeAudioAsync("spaceAudio.playError");

    public Task PlayVictoryAsync() => InvokeAudioAsync("spaceAudio.playVictory");

    public async Task StartMusicAsync(double initialVolume = 0.45)
    {
        try
        {
            await _jsRuntime.InvokeVoidAsync("spaceAudio.startMusic", initialVolume);
        }
        catch (Exception ex) when (ex is JSException or JSDisconnectedException or InvalidOperationException or TaskCanceledException)
        {
            // Ignorer si indisponible
        }
    }

    public async Task SetMusicVolumeAsync(double targetVolume, int durationMs = 800)
    {
        try
        {
            await _jsRuntime.InvokeVoidAsync("spaceAudio.setMusicVolume", targetVolume, durationMs);
        }
        catch (Exception ex) when (ex is JSException or JSDisconnectedException or InvalidOperationException or TaskCanceledException)
        {
            // Ignorer si indisponible
        }
    }

    public Task DuckMusicAsync() => InvokeMuteSafeAsync("spaceAudio.duckMusic");

    public Task UnduckMusicAsync() => InvokeMuteSafeAsync("spaceAudio.unduckMusic");

    public async Task ToggleMuteAsync()
    {
        IsMuted = !IsMuted;
        OnChange?.Invoke();

        try
        {
            await _jsRuntime.InvokeVoidAsync("spaceAudio.setMuted", IsMuted);
        }
        catch (Exception ex) when (ex is JSException or JSDisconnectedException or InvalidOperationException or TaskCanceledException)
        {
            // Ignorer si indisponible
        }
    }

    private async Task InvokeMuteSafeAsync(string functionName)
    {
        try
        {
            await _jsRuntime.InvokeVoidAsync(functionName);
        }
        catch (Exception ex) when (ex is JSException or JSDisconnectedException or InvalidOperationException or TaskCanceledException)
        {
            // Ignorer si indisponible
        }
    }

    private async Task InvokeAudioAsync(string functionName)
    {
        if (IsMuted)
        {
            return;
        }

        try
        {
            await _jsRuntime.InvokeVoidAsync(functionName);
        }
        catch (Exception ex) when (ex is JSException or JSDisconnectedException or InvalidOperationException or TaskCanceledException)
        {
            // Circuit déjà déconnecté ou navigateur indisponible
        }
    }
}
