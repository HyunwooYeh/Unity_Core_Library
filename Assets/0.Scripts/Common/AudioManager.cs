using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum BGM
{
    lobby,
    COUNT
}

public enum SFX
{
    chapter_clear,
    stage_clear,
    ui_button_click,
    COUNT
}
public class AudioManager : SingletonBehaviour<AudioManager>
{
    public Transform bgmTrs;
    public Transform sfxTrs;
    
    private const string AUDIO_PATH = "Audio";
    private readonly Dictionary<BGM, AudioSource> bgmPlayer = new ();
    private readonly Dictionary<SFX, AudioSource> sfxPlayer = new ();
    private readonly Dictionary<BGM, AudioClip> bgmCache = new();
    private readonly Dictionary<SFX, AudioClip> sfxCache = new();
    private bool _isMute;
    private AudioSource currentBGMSource;

    private AudioSource GetOrCreateSource<TEnum>(Dictionary<TEnum, AudioSource> pool, Transform parent, TEnum key, bool loop) where TEnum : Enum
    {
        if (!pool.TryGetValue(key, out var source))
        {
            var newGO = new GameObject(key.ToString());
            source = newGO.AddComponent<AudioSource>();
            source.loop = loop;
            source.playOnAwake = false;
            newGO.transform.parent = parent;
            pool[key] = source;
        }
        source.mute = _isMute;
        return source;
    }

    private IEnumerator LoadClipAsync<TEnum>(Dictionary<TEnum, AudioClip> cache, string path, TEnum key, Action<AudioClip> onLoaded) where TEnum : Enum
    {
        if (!cache.TryGetValue(key, out var clip))
        {
            var request = Resources.LoadAsync<AudioClip>(path);
            yield return request;
            clip = request.asset as AudioClip;
            if (!clip)
            {
                Logger.LogError($"{key} not found");
                yield break;
            }

            cache[key] = clip;
        }

        onLoaded?.Invoke(clip);
    }

    protected override void Init()
    {
        base.Init();
    }

    public void OnLoadUserData()
    {
        var userSettingsData = UserDataManager.instance.GetUserData<UserSettingsData>();
        if (userSettingsData != null && userSettingsData.Sound == false)
        {
            SetMute(true);
        }
        
    }
    public void PlayBGM(BGM bgm) => StartCoroutine(PlayBGMRoutine(bgm));

    private IEnumerator PlayBGMRoutine(BGM bgm)
    {
        if (currentBGMSource)
        {
            currentBGMSource.Stop();
            currentBGMSource = null;
        }

        var source = GetOrCreateSource(bgmPlayer, bgmTrs, bgm, true);

        AudioClip clip = null;
        yield return LoadClipAsync(bgmCache, $"{AUDIO_PATH}/{bgm}", bgm, c => clip = c);
        if (!clip) yield break;

        source.clip = clip;
        currentBGMSource = source;
        currentBGMSource.Play();
    }

    public void PauseBGM()
    {
        if (currentBGMSource) currentBGMSource.Pause();
    }

    public void ResumeBGM()
    {
        if (currentBGMSource) currentBGMSource.UnPause();
    }

    public void StopBGM()
    {
        if (currentBGMSource) currentBGMSource.Stop();
    }

    public void PlaySFX(SFX sfx) => StartCoroutine(PlaySFXRoutine(sfx));

    private IEnumerator PlaySFXRoutine(SFX sfx)
    {
        var source = GetOrCreateSource(sfxPlayer, sfxTrs, sfx, false);

        AudioClip clip = null;
        yield return LoadClipAsync(sfxCache, $"{AUDIO_PATH}/{sfx}", sfx, c => clip = c);
        if (!clip) yield break;

        source.clip = clip;
        source.Play();
    }

    public void SetMute(bool mute)
    {
        _isMute = mute;
        foreach (var bgm in bgmPlayer)
            bgm.Value.mute = mute;
        
        foreach (var sfx in sfxPlayer)
            sfx.Value.mute = mute;
        AudioListener.pause = mute;
    }
}
