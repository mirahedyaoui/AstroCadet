window.astroSpeech = (function () {
    let currentUtterance = null;

    function clearCurrentCallbacks() {
        if (currentUtterance) {
            currentUtterance.onend = null;
            currentUtterance.onerror = null;
            currentUtterance = null;
        }
    }

    return {
        parler: function (texte, dotNetRef) {
            if (!("speechSynthesis" in window)) {
                if (dotNetRef) {
                    dotNetRef.invokeMethodAsync("NotifierFinLecture");
                }
                return false;
            }

            try {
                clearCurrentCallbacks();
                window.speechSynthesis.cancel();

                const utterance = new SpeechSynthesisUtterance(texte);
                utterance.lang = "fr-FR";
                utterance.rate = 0.95;
                utterance.pitch = 1.02;

                const voices = window.speechSynthesis.getVoices();
                if (voices && voices.length > 0) {
                    const frVoice = voices.find(v => v.lang && v.lang.toLowerCase().startsWith("fr"));
                    if (frVoice) {
                        utterance.voice = frVoice;
                    }
                }

                utterance.onend = function () {
                    currentUtterance = null;
                    if (dotNetRef) {
                        dotNetRef.invokeMethodAsync("NotifierFinLecture");
                    }
                };

                utterance.onerror = function () {
                    currentUtterance = null;
                    if (dotNetRef) {
                        dotNetRef.invokeMethodAsync("NotifierFinLecture");
                    }
                };

                currentUtterance = utterance;
                window.speechSynthesis.speak(utterance);
                return true;
            } catch {
                currentUtterance = null;
                if (dotNetRef) {
                    dotNetRef.invokeMethodAsync("NotifierFinLecture");
                }
                return false;
            }
        },

        arreter: function () {
            clearCurrentCallbacks();
            if ("speechSynthesis" in window) {
                try {
                    window.speechSynthesis.cancel();
                } catch {
                    // Ignorer si indisponible
                }
            }
        }
    };
})();
