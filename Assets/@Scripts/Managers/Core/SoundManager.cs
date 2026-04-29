using System.Collections.Generic;
using UnityEngine;
using static Define;

public class SoundManager
{
    AudioSource[] _audioSources = new AudioSource[(int)ESound.Max];
    Dictionary<string, AudioClip> _audioClips = new Dictionary<string, AudioClip>();

    public float[] Volumes { get; private set; } = new float[(int)ESound.Max];

    public void Init()
    {
        GameObject root = GameObject.Find("@SoundRoot");
        if (root == null)
        {
            root = new GameObject { name = "@SoundRoot" };
            Object.DontDestroyOnLoad(root);

            string[] names = System.Enum.GetNames(typeof(ESound));
            for (int i = 0; i < (int)ESound.Max; i++)
            {
                GameObject go = new GameObject { name = names[i] };
                _audioSources[i] = go.AddComponent<AudioSource>();
                go.transform.SetParent(root.transform);
                Volumes[i] = 1f;
            }

            _audioSources[(int)ESound.Bgm].loop = true;
            _audioSources[(int)ESound.SubBgm].loop = true;
        }
    }

    public void Clear()
    {
        foreach (var src in _audioSources)
        {
            if (src == null) continue;
            src.clip = null;
            src.Stop();
        }
        _audioClips.Clear();
    }

    public void Play(string key, ESound type = ESound.Effect, float pitch = 1f)
    {
        AudioClip clip = GetOrAddClip(key, type);
        if (clip == null) return;

        AudioSource src = _audioSources[(int)type];
        if (type == ESound.Bgm || type == ESound.SubBgm)
        {
            if (src.isPlaying) src.Stop();
            src.clip = clip;
            src.pitch = pitch;
            src.volume = Volumes[(int)type];
            src.Play();
        }
        else
        {
            src.pitch = pitch;
            src.PlayOneShot(clip, Volumes[(int)type]);
        }
    }

    public void Stop(ESound type)
    {
        _audioSources[(int)type]?.Stop();
    }

    public void SetVolume(ESound type, float volume)
    {
        Volumes[(int)type] = Mathf.Clamp01(volume);
        if (type == ESound.Bgm || type == ESound.SubBgm)
            _audioSources[(int)type].volume = Volumes[(int)type];
    }

    AudioClip GetOrAddClip(string key, ESound type)
    {
        string path = $"Sounds/{(type == ESound.Bgm ? "Bgm" : "Effect")}/{key}";
        if (_audioClips.TryGetValue(path, out AudioClip cached))
            return cached;

        AudioClip clip = Managers.Resource.Load<AudioClip>(path);
        if (clip == null)
        {
            Debug.LogWarning($"[SoundManager] Missing clip : {path}");
            return null;
        }

        _audioClips[path] = clip;
        return clip;
    }
}
