mergeInto(LibraryManager.library, {
    BRY_Init: function (callbackObjectNamePtr) {
        const callbackObjectName = UTF8ToString(callbackObjectNamePtr);
        const state = window.brainrotYandexState = window.brainrotYandexState || {
            sdk: null,
            player: null,
            playerPromise: null,
            initPromise: null,
            callbackObjectName: null,
            pauseListenersReady: false
        };

        state.callbackObjectName = callbackObjectName;

        const send = function (method, value) {
            if (state.callbackObjectName) {
                SendMessage(state.callbackObjectName, method, value || "");
            }
        };

        const loadSdk = function () {
            if (window.YaGames) {
                return Promise.resolve();
            }

            if (window.brainrotLoadYandexSdk) {
                return window.brainrotLoadYandexSdk();
            }

            if (window.brainrotYandexSdkScriptPromise) {
                return window.brainrotYandexSdkScriptPromise;
            }

            window.brainrotYandexSdkScriptPromise = new Promise(function (resolve, reject) {
                const script = document.createElement("script");
                script.src = "/sdk.js";
                script.async = true;
                script.dataset.brainrotYandexSdk = "1";
                script.onload = function () {
                    if (window.YaGames) {
                        resolve();
                    } else {
                        reject(new Error("YaGames object was not created"));
                    }
                };
                script.onerror = function () {
                    reject(new Error("Failed to load /sdk.js"));
                };
                document.head.appendChild(script);
            });

            return window.brainrotYandexSdkScriptPromise;
        };

        const initSdk = function () {
            if (state.sdk) {
                return Promise.resolve(state.sdk);
            }

            if (window.ysdk) {
                state.sdk = window.ysdk;
                return Promise.resolve(state.sdk);
            }

            if (window.brainrotYandexInitPromise) {
                return window.brainrotYandexInitPromise.then(function (sdk) {
                    state.sdk = sdk;
                    return sdk;
                });
            }

            return loadSdk()
                .then(function () { return window.YaGames.init(); })
                .then(function (sdk) {
                    state.sdk = sdk;
                    window.ysdk = sdk;
                    return sdk;
                });
        };

        if (!state.initPromise) {
            state.initPromise = initSdk()
                .then(function (sdk) {
                    if (!state.pauseListenersReady && sdk && sdk.on) {
                        sdk.on("game_api_pause", function () { send("OnYandexPause", ""); });
                        sdk.on("game_api_resume", function () { send("OnYandexResume", ""); });
                        state.pauseListenersReady = true;
                    }

                    const lang = sdk && sdk.environment && sdk.environment.i18n && sdk.environment.i18n.lang
                        ? sdk.environment.i18n.lang
                        : "ru";
                    SendMessage(callbackObjectName, "OnYandexSdkReady", lang);
                })
                .catch(function (error) {
                    const message = error && error.message ? error.message : "Yandex SDK initialization failed";
                    SendMessage(callbackObjectName, "OnYandexSdkError", message);
                });
        } else {
            state.initPromise
                .then(function () {
                    const lang = state.sdk && state.sdk.environment && state.sdk.environment.i18n && state.sdk.environment.i18n.lang
                        ? state.sdk.environment.i18n.lang
                        : "ru";
                    SendMessage(callbackObjectName, "OnYandexSdkReady", lang);
                })
                .catch(function (error) {
                    const message = error && error.message ? error.message : "Yandex SDK initialization failed";
                    SendMessage(callbackObjectName, "OnYandexSdkError", message);
                });
        }
    },

    BRY_LoadingReady: function () {
        const sdk = window.brainrotYandexState && window.brainrotYandexState.sdk;
        if (sdk && sdk.features && sdk.features.LoadingAPI && sdk.features.LoadingAPI.ready) {
            sdk.features.LoadingAPI.ready();
        }
    },

    BRY_GameplayStart: function () {
        const sdk = window.brainrotYandexState && window.brainrotYandexState.sdk;
        if (sdk && sdk.features && sdk.features.GameplayAPI && sdk.features.GameplayAPI.start) {
            sdk.features.GameplayAPI.start();
        }
    },

    BRY_GameplayStop: function () {
        const sdk = window.brainrotYandexState && window.brainrotYandexState.sdk;
        if (sdk && sdk.features && sdk.features.GameplayAPI && sdk.features.GameplayAPI.stop) {
            sdk.features.GameplayAPI.stop();
        }
    },

    BRY_ShowInterstitial: function (callbackObjectNamePtr) {
        const callbackObjectName = UTF8ToString(callbackObjectNamePtr);
        const sdk = window.brainrotYandexState && window.brainrotYandexState.sdk;
        if (!sdk || !sdk.adv || !sdk.adv.showFullscreenAdv) {
            SendMessage(callbackObjectName, "OnInterstitialFinished", "0");
            return;
        }

        sdk.adv.showFullscreenAdv({
            callbacks: {
                onClose: function (wasShown) {
                    SendMessage(callbackObjectName, "OnInterstitialFinished", wasShown ? "1" : "0");
                },
                onError: function () {
                    SendMessage(callbackObjectName, "OnInterstitialFinished", "0");
                }
            }
        });
    },

    BRY_ShowRewarded: function (callbackObjectNamePtr) {
        const callbackObjectName = UTF8ToString(callbackObjectNamePtr);
        const sdk = window.brainrotYandexState && window.brainrotYandexState.sdk;
        if (!sdk || !sdk.adv || !sdk.adv.showRewardedVideo) {
            SendMessage(callbackObjectName, "OnRewardedFinished", "0");
            return;
        }

        sdk.adv.showRewardedVideo({
            callbacks: {
                onRewarded: function () {
                    SendMessage(callbackObjectName, "OnRewardedReward", "");
                },
                onClose: function (wasShown) {
                    SendMessage(callbackObjectName, "OnRewardedFinished", wasShown ? "1" : "0");
                },
                onError: function () {
                    SendMessage(callbackObjectName, "OnRewardedFinished", "0");
                }
            }
        });
    },

    BRY_LoadProgress: function (callbackObjectNamePtr) {
        const callbackObjectName = UTF8ToString(callbackObjectNamePtr);
        const state = window.brainrotYandexState;

        const sendFailure = function (error) {
            const message = error && error.message ? error.message : "Yandex progress load failed";
            SendMessage(callbackObjectName, "OnYandexProgressLoadFailed", message);
        };

        const sdkPromise = function () {
            if (state && state.sdk) {
                return Promise.resolve(state.sdk);
            }
            if (window.ysdk) {
                return Promise.resolve(window.ysdk);
            }
            if (state && state.initPromise) {
                return state.initPromise.then(function () {
                    if (state.sdk) {
                        return state.sdk;
                    }
                    if (window.ysdk) {
                        return window.ysdk;
                    }
                    throw new Error("Yandex SDK is not initialized");
                });
            }
            return Promise.reject(new Error("Yandex SDK is not initialized"));
        };

        const playerPromise = function () {
            if (!state) {
                return Promise.reject(new Error("Yandex SDK state is unavailable"));
            }
            if (state.player) {
                return Promise.resolve(state.player);
            }
            if (state.playerPromise) {
                return state.playerPromise;
            }

            state.playerPromise = sdkPromise()
                .then(function (sdk) {
                    if (!sdk.getPlayer) {
                        throw new Error("Yandex player API is unavailable");
                    }
                    return sdk.getPlayer();
                })
                .then(function (player) {
                    state.player = player;
                    return player;
                })
                .catch(function (error) {
                    state.playerPromise = null;
                    throw error;
                });

            return state.playerPromise;
        };

        playerPromise()
            .then(function (player) {
                if (!player.getStats) {
                    throw new Error("Yandex player stats API is unavailable");
                }
                return player.getStats(["bestScore", "bestRound"]);
            })
            .then(function (stats) {
                const bestScore = stats && Number.isFinite(Number(stats.bestScore)) ? Number(stats.bestScore) : 0;
                const bestRound = stats && Number.isFinite(Number(stats.bestRound)) ? Number(stats.bestRound) : 0;
                SendMessage(
                    callbackObjectName,
                    "OnYandexProgressLoaded",
                    Math.max(0, Math.floor(bestScore)) + "|" + Math.max(0, Math.floor(bestRound))
                );
            })
            .catch(sendFailure);
    },

    BRY_SaveProgress: function (bestScore, bestRound) {
        const state = window.brainrotYandexState;

        const sdkPromise = function () {
            if (state && state.sdk) {
                return Promise.resolve(state.sdk);
            }
            if (window.ysdk) {
                return Promise.resolve(window.ysdk);
            }
            if (state && state.initPromise) {
                return state.initPromise.then(function () {
                    if (state.sdk) {
                        return state.sdk;
                    }
                    if (window.ysdk) {
                        return window.ysdk;
                    }
                    throw new Error("Yandex SDK is not initialized");
                });
            }
            return Promise.reject(new Error("Yandex SDK is not initialized"));
        };

        const playerPromise = function () {
            if (!state) {
                return Promise.reject(new Error("Yandex SDK state is unavailable"));
            }
            if (state.player) {
                return Promise.resolve(state.player);
            }
            if (state.playerPromise) {
                return state.playerPromise;
            }

            state.playerPromise = sdkPromise()
                .then(function (sdk) {
                    if (!sdk.getPlayer) {
                        throw new Error("Yandex player API is unavailable");
                    }
                    return sdk.getPlayer();
                })
                .then(function (player) {
                    state.player = player;
                    return player;
                })
                .catch(function (error) {
                    state.playerPromise = null;
                    throw error;
                });

            return state.playerPromise;
        };

        playerPromise()
            .then(function (player) {
                if (!player.setStats) {
                    throw new Error("Yandex player stats API is unavailable");
                }
                return player.setStats({
                    bestScore: Math.max(0, Math.floor(Number(bestScore) || 0)),
                    bestRound: Math.max(0, Math.floor(Number(bestRound) || 0))
                });
            })
            .catch(function (error) {
                console.warn(error && error.message ? error.message : "Yandex progress save failed");
            });
    }
});
