window.spaceAudio = (function () {
    let ctx = null;
    let isMuted = false;

    // Lecteur de musique orchestrale de fond (/audio/theme.mp3)
    let bgm = null;
    let musicStarted = false;
    let baseVolume = 0.45;
    let isDucked = false;
    let fadeRaf = null;
    const DUCK_VOLUME = 0.04;

    function getContext() {
        if (isMuted) {
            return null;
        }

        const AudioCtx = window.AudioContext || window.webkitAudioContext;
        if (!AudioCtx) {
            return null;
        }

        if (!ctx) {
            ctx = new AudioCtx();
        }

        if (ctx.state === "suspended") {
            ctx.resume().catch(function () { });
        }

        return ctx;
    }

    function ensureBgm() {
        if (!bgm) {
            bgm = new Audio("/audio/theme.mp3");
            bgm.loop = true;
            bgm.preload = "auto";
            bgm.volume = 0;
        }
        return bgm;
    }

    function getTargetVolume() {
        if (isMuted) {
            return 0;
        }
        return isDucked ? DUCK_VOLUME : baseVolume;
    }

    function fadeVolumeTo(targetVolume, durationMs, onComplete) {
        const audio = ensureBgm();
        const clampedTarget = Math.max(0, Math.min(1, targetVolume));

        if (fadeRaf !== null) {
            cancelAnimationFrame(fadeRaf);
            fadeRaf = null;
        }

        if (!durationMs || durationMs <= 0) {
            audio.volume = clampedTarget;
            if (onComplete) onComplete();
            return;
        }

        const startVolume = audio.volume;
        const startTime = performance.now();

        function step(now) {
            const elapsed = now - startTime;
            const progress = Math.min(1, elapsed / durationMs);
            // Courbe douce ease-out
            const eased = 1 - Math.pow(1 - progress, 2);
            audio.volume = Math.max(0, Math.min(1, startVolume + (clampedTarget - startVolume) * eased));

            if (progress < 1) {
                fadeRaf = requestAnimationFrame(step);
            } else {
                fadeRaf = null;
                audio.volume = clampedTarget;
                if (onComplete) onComplete();
            }
        }

        fadeRaf = requestAnimationFrame(step);
    }

    function playTone(audioCtx, type, freqStart, freqEnd, startTime, duration, peakGain) {
        const osc = audioCtx.createOscillator();
        const gain = audioCtx.createGain();

        osc.type = type;
        osc.frequency.setValueAtTime(freqStart, startTime);
        if (freqEnd !== freqStart) {
            osc.frequency.exponentialRampToValueAtTime(Math.max(20, freqEnd), startTime + duration);
        }

        gain.gain.setValueAtTime(0.0001, startTime);
        gain.gain.exponentialRampToValueAtTime(peakGain, startTime + Math.min(0.018, duration * 0.25));
        gain.gain.exponentialRampToValueAtTime(0.0001, startTime + duration);

        osc.connect(gain);
        gain.connect(audioCtx.destination);

        osc.start(startTime);
        osc.stop(startTime + duration + 0.02);
    }

    return {
        getMuted: function () {
            return isMuted;
        },

        setMuted: function (muted) {
            isMuted = Boolean(muted);
            const audio = ensureBgm();

            if (isMuted) {
                audio.muted = true;
                fadeVolumeTo(0, 180, function () {
                    if (isMuted && !audio.paused) {
                        audio.pause();
                    }
                });
            } else {
                audio.muted = false;
                if (musicStarted) {
                    audio.play().then(function () {
                        fadeVolumeTo(getTargetVolume(), 500);
                    }).catch(function () { });
                }
            }

            return isMuted;
        },

        toggleMute: function () {
            return this.setMuted(!isMuted);
        },

        // Démarre la musique de fond avec un fondu entrant (fade-in)
        startMusic: function (initialVolume) {
            if (typeof initialVolume === "number") {
                baseVolume = Math.max(0, Math.min(1, initialVolume));
            }

            const audio = ensureBgm();
            musicStarted = true;

            if (isMuted) {
                audio.muted = true;
                return false;
            }

            audio.muted = false;
            if (audio.paused) {
                audio.volume = 0;
                audio.play().then(function () {
                    fadeVolumeTo(getTargetVolume(), 900);
                }).catch(function () {
                    // Autoplay bloqué avant interaction utilisateur
                });
            } else {
                fadeVolumeTo(getTargetVolume(), 700);
            }

            return true;
        },

        // Ajuste doucement le volume de croisière (ex: 0.45 sur l'intro -> 0.18 sur la carte)
        setMusicVolume: function (targetVolume, durationMs) {
            baseVolume = Math.max(0, Math.min(1, targetVolume));
            if (bgm && musicStarted && !isMuted && !isDucked) {
                fadeVolumeTo(baseVolume, typeof durationMs === "number" ? durationMs : 800);
            }
        },

        // Auto-Ducking : baisse le volume musical à 0.04 en 300 ms pendant la voix
        duckMusic: function () {
            isDucked = true;
            if (bgm && musicStarted && !isMuted) {
                fadeVolumeTo(DUCK_VOLUME, 300);
            }
        },

        // Remonte le volume musical à 0.18 (ou baseVolume) en 500 ms après la voix
        unduckMusic: function () {
            isDucked = false;
            if (bgm && musicStarted && !isMuted) {
                fadeVolumeTo(baseVolume, 500);
            }
        },

        // Léger blip cristallin aigu très court (600 Hz -> 900 Hz, 80 ms)
        playClick: function () {
            const audioCtx = getContext();
            if (!audioCtx) return;

            const now = audioCtx.currentTime;
            playTone(audioCtx, "sine", 600, 900, now, 0.08, 0.075);
        },

        // Souffle ascendant doux filtré (bruit blanc filtré + onde grave montante sur 1,2 s)
        playJetpack: function () {
            const audioCtx = getContext();
            if (!audioCtx) return;

            const now = audioCtx.currentTime;
            const duration = 1.2;

            const sampleCount = Math.floor(audioCtx.sampleRate * duration);
            const buffer = audioCtx.createBuffer(1, sampleCount, audioCtx.sampleRate);
            const data = buffer.getChannelData(0);
            for (let i = 0; i < sampleCount; i++) {
                data[i] = (Math.random() * 2 - 1) * 0.6;
            }

            const noise = audioCtx.createBufferSource();
            noise.buffer = buffer;

            const filter = audioCtx.createBiquadFilter();
            filter.type = "bandpass";
            filter.Q.setValueAtTime(1.8, now);
            filter.frequency.setValueAtTime(240, now);
            filter.frequency.exponentialRampToValueAtTime(1150, now + duration);

            const noiseGain = audioCtx.createGain();
            noiseGain.gain.setValueAtTime(0.0001, now);
            noiseGain.gain.exponentialRampToValueAtTime(0.08, now + 0.22);
            noiseGain.gain.exponentialRampToValueAtTime(0.0001, now + duration);

            noise.connect(filter);
            filter.connect(noiseGain);
            noiseGain.connect(audioCtx.destination);

            noise.start(now);
            noise.stop(now + duration + 0.02);

            playTone(audioCtx, "triangle", 95, 240, now, duration, 0.065);
        },

        // Petit accord arpégé lumineux (Do5 - Mi5 - Sol5, 300 ms)
        playSuccess: function () {
            const audioCtx = getContext();
            if (!audioCtx) return;

            const now = audioCtx.currentTime;
            const notes = [523.25, 659.25, 783.99];
            notes.forEach(function (freq, idx) {
                playTone(audioCtx, "sine", freq, freq, now + idx * 0.08, 0.14, 0.085);
            });
        },

        // Double note grave douce et bienveillante (220 Hz -> 180 Hz, 250 ms)
        playError: function () {
            const audioCtx = getContext();
            if (!audioCtx) return;

            const now = audioCtx.currentTime;
            playTone(audioCtx, "sine", 220, 210, now, 0.11, 0.07);
            playTone(audioCtx, "sine", 185, 180, now + 0.11, 0.14, 0.065);
        },

        // Fanfare spatiale joyeuse de 4 notes montantes
        playVictory: function () {
            const audioCtx = getContext();
            if (!audioCtx) return;

            const now = audioCtx.currentTime;
            const notes = [
                { freq: 523.25, start: 0.00, dur: 0.15 },
                { freq: 659.25, start: 0.11, dur: 0.15 },
                { freq: 783.99, start: 0.22, dur: 0.16 },
                { freq: 1046.50, start: 0.34, dur: 0.38 }
            ];

            notes.forEach(function (n) {
                playTone(audioCtx, "triangle", n.freq, n.freq, now + n.start, n.dur, 0.08);
                playTone(audioCtx, "sine", n.freq, n.freq, now + n.start, n.dur, 0.055);
            });
        }
    };
})();
