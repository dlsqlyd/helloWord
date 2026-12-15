using UnityEngine;
using System.Collections.Generic;
#if BEEWORD_DH_ONLINE
using DH.NativeCore.Platform;
#endif
#if UNITY_EDITOR
using UnityEditor;
#endif
using UnityEngine.Scripting;
#if WECHAT_MINI
using WeChatWASM;
#endif

namespace SP.Framework
{
    public partial class SoundManager
    {
#if WECHAT_MINI

    [Preserve]
    private class WXAudioSource
    {
        public WXInnerAudioContext source;
        public bool isCanPlay;
    }
    
#if UNITY_EDITOR
    private List<AudioSource> _audioSourcesPool;
    private List<AudioSource> _bgmSourcesPool;
#endif
        
    private Dictionary<string, WXAudioSource> _wxAudioSourcesPool;
    private Dictionary<string, WXAudioSource> _wxBgmSourcesPool;
    private bool isIosPlatform;

    private void InitForWx()
    {
#if UNITY_EDITOR
        _audioSourcesPool = new List<AudioSource>();
        _bgmSourcesPool = new List<AudioSource>();
#endif
        
        _wxAudioSourcesPool = new Dictionary<string, WXAudioSource>();
        _wxBgmSourcesPool = new Dictionary<string, WXAudioSource>();
        isIosPlatform = true;//DeviceUtility.GetPlatform() == "IOS";

    }
    
    private void ClearForWx()
    {
#if UNITY_EDITOR
        foreach (var poolItem in _audioSourcesPool)
        {
            poolItem.clip = null;
            GameObject.Destroy(poolItem);
        }
        foreach (var poolItem in _bgmSourcesPool)
        {
            poolItem.clip = null;
            GameObject.Destroy(poolItem);
        }
        _audioSourcesPool.Clear();
        _bgmSourcesPool.Clear();
#endif
        
        foreach (var audioSource in _wxAudioSourcesPool.Values)
        {
            audioSource.source.Destroy();
        }
        foreach (var audioSource in _wxBgmSourcesPool.Values)
        {
            audioSource.source.Destroy();
        }
        
        _wxAudioSourcesPool.Clear();
        _wxBgmSourcesPool.Clear();
    }

    public void StopBgm()
    {
#if UNITY_EDITOR
        foreach (var poolItem in _bgmSourcesPool)
        {
            if (poolItem.isPlaying)
            {
                poolItem.Stop();
            }
        }
#else
        if (isIosPlatform)
        {
            foreach (var audioSource in _wxBgmSourcesPool.Values)
            {
                if (audioSource.source.isPlaying)
                {
                    audioSource.source.Stop();
                    audioSource.source.OffCanplay();
                }
            }
        }
        else
        {
            foreach (var audioSource in _wxBgmSourcesPool.Values)
            {
                audioSource.source.Destroy();
            }
            _wxBgmSourcesPool.Clear();
        }
#endif
    }

    private void PlayBgmForWx(string audioPath)
    {
#if UNITY_EDITOR
        var audioClip = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/GameRes/" + audioPath);
        if (audioClip)
        {
            StopBgm();
            AudioSource audioSource = GetBGMSourceFromPool();
            audioSource.clip = audioClip;
            audioSource.loop = true;
            audioSource.volume = GetBgmVolume() / 100f;
            audioSource.Play();
        }
#else
        StopBgm();
        // SP.Base.RELog.LogError(" PlayBgmForWx  audioPath = " + audioPath);
        var audioSource = GetWXBGMSourceFromPool(audioPath);
        if (audioSource != null)
        {
            if (audioSource.isCanPlay)
            {
                audioSource.source.loop = true;
                audioSource.source.volume = GetBgmVolume() / 100f;
                audioSource.source.Play();
                // SP.Base.RELog.LogError("cache bg audio real play" +  audioSource.source.src);
            }
            else
            {
                audioSource.source.OnCanplay(() =>
                {
                    if (CurBgmPath != audioPath)
                        return;

                    audioSource.isCanPlay = true;
                    audioSource.source.loop = true;
                    audioSource.source.volume = GetBgmVolume() / 100f;
                    audioSource.source.Play();
                    // SP.Base.RELog.LogError("cache bg audio OnPlay playing = " +  audioSource.source.src);
                });
                audioSource.source.OnPlay(() =>
                {
                    audioSource.source.volume = GetBgmVolume() / 100f;
                    // SP.Base.RELog.LogError("cache bg audio OnPlay playing = " +  audioSource.source.src);

                });
            }
            return;
        }
        var audio = WX.CreateInnerAudioContext(new InnerAudioContextParam()
        {
            src = audioPath,
            needDownload = true
        });
        audioSource = new WXAudioSource()
        {
            isCanPlay = false,
            source = audio
        };
        if (!isIosPlatform && _wxBgmSourcesPool.ContainsKey(audioPath))
        {
            _wxBgmSourcesPool[audioPath].source.Destroy();
            _wxBgmSourcesPool.Remove(audioPath);
        }
        _wxBgmSourcesPool.Add(audioPath, audioSource);
        // 在可以播放时播放
        audio.OnCanplay(() =>
        {
            if (CurBgmPath != audioPath)
                return;

            audioSource.isCanPlay = true;
            audio.loop = true;
            audio.volume = GetBgmVolume() / 100f;
            // SP.Base.RELog.LogError(" bg audio OnPlay playing = " + audio.src);
            audio.Play();
        });
        audio.OnPlay(() =>
        {
            audio.volume = GetBgmVolume() / 100f;
            //   SP.Base.RELog.LogError(" bg audio OnPlay src = " + audio.src);
        });
        audio.OnEnded(() =>
        {
            // SP.Base.RELog.LogError(" bg audio end src = " + audio.src);
        });
        
        audio.OnPause(() =>
        {
            if (!isIosPlatform)
            {
                // audio.loop = true;
                // audio.Play();
                PlayBgmForWx(audio.src);
            }
            // SP.Base.RELog.LogError(" bg audio Pause" );
        });

         audio.OnError((InnerAudioContextOnErrorListenerResult error) =>
        {
            // SP.Base.RELog.LogError(" bg audio error + " + error.errMsg + " / code = " + error.errCode);
        });
#endif
    }

    private void OnBgmVolumeChanged()
    {
        var value = GetBgmVolume();
        // Debug.LogError("====OnBgmVolumeChanged=1=== value = " + value);
        if (value == 0)
        {
            StopBgm();
        }
        else
        {
            // Debug.LogError("====OnBgmVolumeChanged=2=== HasBgmPlaying = " + HasBgmPlaying());
            if (string.IsNullOrEmpty(CurBgmPath))
                return;
            if (!HasBgmPlaying())
            {
                PlayBgmForWx(CurBgmPath);
            }
            else
            {
                var audioSource = GetWXBGMSourceFromPool(CurBgmPath);
                if (audioSource != null)
                {
                    audioSource.source.volume = value / 100f;
                    // audioSource.source.Play();
                    // SP.Base.RELog.LogError("====OnBgmVolumeChanged=3=== ");
                }
            }
        }
    }

    private bool HasBgmPlaying()
    {
        bool hasPlaying = false;
        
#if UNITY_EDITOR
        foreach (var poolItem in _bgmSourcesPool)
        {
            if (poolItem.isPlaying)
            {
                hasPlaying = true;
                break;
            }
        }
#else
        foreach (var audioSource in _wxBgmSourcesPool.Values)
        {
            if (audioSource.source.isPlaying)
            {
                hasPlaying = true;
                break;
            }
        }
#endif

        return hasPlaying;
    }

    private void PlayEffectForWx(string audioPath, int targetVol = 0)
    {
        var volume = GetEffectVolume();
        if (targetVol > 0)
            volume = targetVol;
        if (volume == 0)
        {
            return;
        }        
#if UNITY_EDITOR
        var audioClip = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/GameRes/" + audioPath);
        if (audioClip)
        {
            AudioSource audioSource = GetAudioSourceFromPool();
            audioSource.clip = audioClip;
            audioSource.loop = false;
            audioSource.volume = volume / 100f;
            audioSource.Play();
        }
#else
        // SP.Base.RELog.LogError(" first Play audio effect  audioPath = " + audioPath);
        var audioSource = GetWXAudioSourceFromPool(audioPath);
        if (audioSource != null)
        {
            if (audioSource.isCanPlay)
            {
                audioSource.source.loop = false;
                audioSource.source.volume = volume / 100f;
                audioSource.source.Play();
            }
            else
            {
                audioSource.source.OnCanplay(() =>
                {
                    var curVolume = volume / 100f;
                    var oldBool = audioSource.isCanPlay;
                    audioSource.isCanPlay = true;
                    audioSource.source.loop = false;
                    audioSource.source.volume = curVolume;
                    if (!oldBool)
                        audioSource.source.Play();
                    // SP.Base.RELog.LogError(" 000000Play audio effect OnCanplay audioPath = " +  audioSource.source.src);
                });
                
                audioSource.source.OnPlay(() =>
                {
                    var curVolume = volume / 100f;
                    audioSource.source.volume = curVolume;
                    // SP.Base.RELog.LogError(" 000000Play audio effect OnPlay audioPath = " +  audioSource.source.src);
                });

                 audioSource.source.OnError((InnerAudioContextOnErrorListenerResult error) =>
                {
                    SP.Base.RELog.LogError(" 0000000 effect audio error + " + error.errMsg + " / code = " + error.errCode);
                });

                  audioSource.source.OnPause(() =>
                {                    
                    // SP.Base.RELog.LogError(" 0000000 effect audio OnPause" );
                });
            }
            return;
        }
        var audio = WX.CreateInnerAudioContext(new InnerAudioContextParam()
        {
            src = audioPath,
            needDownload = true
        });
        audioSource = new WXAudioSource()
        {
            isCanPlay = false,
            source = audio
        };
        // if (isIosPlatform)
            _wxAudioSourcesPool.Add(audioPath, audioSource);
        // 在可以播放时播放
        audio.OnCanplay(() =>
        {
            var curVolume = volume / 100f;
            var oldBool = audioSource.isCanPlay;
            audioSource.isCanPlay = true;
            audio.loop = false;
            audio.volume = curVolume;
            if (!oldBool)
                audio.Play();
            // SP.Base.RELog.LogError(" Play audio effect OnCanplay audioPath = " +  audio.src + " / oldBool = " + oldBool + " / newBool =" + audioSource.isCanPlay);

        });
        audio.OnPlay(() =>
        {
            var curVolume = volume / 100f;
            audio.volume = curVolume;
            // SP.Base.RELog.LogError(" Play audio effect OnPlay audioPath = " +  audio.src);
        });

        audio.OnError((InnerAudioContextOnErrorListenerResult error) =>
        {
            SP.Base.RELog.LogError(" effect audio error + " + error.errMsg + " / code = " + error.errCode);
        });

        audio.OnPause(() =>
        {                    
            // SP.Base.RELog.LogError(" effect audio OnPause" );
        });
#endif
    }

    private void OnBattleEffectVolumeChanged()
    {
#if UNITY_EDITOR
        foreach (var poolItem in _audioSourcesPool)
        {
            if (poolItem.isPlaying)
                poolItem.volume = GetEffectVolume() / 100f;
        }
#else
        foreach (var audioSource in _wxAudioSourcesPool.Values)
        {
            if (audioSource.source.isPlaying)
                audioSource.source.volume = GetEffectVolume() / 100f;
        }
#endif
    }

#if UNITY_EDITOR
    private AudioSource GetBGMSourceFromPool()
    {
        AudioSource audioSource;
        foreach (var poolItem in _bgmSourcesPool)
        {
            if (!poolItem.isPlaying)
            {
                audioSource = poolItem;
                return audioSource;
            }
        }

        audioSource = soundRoot.AddComponent<AudioSource>();
        _bgmSourcesPool.Add(audioSource);
        return audioSource;
    }
    
    private AudioSource GetAudioSourceFromPool()
    {
        AudioSource audioSource;
        foreach (var poolItem in _audioSourcesPool)
        {
            if (!poolItem.isPlaying)
            {
                audioSource = poolItem;
                return audioSource;
            }
        }

        audioSource = soundRoot.AddComponent<AudioSource>();
        _audioSourcesPool.Add(audioSource);
        return audioSource;
    }
#endif
    
    private WXAudioSource GetWXAudioSourceFromPool(string path)
    {
        // if (!isIosPlatform)
        //     return null;
        if (_wxAudioSourcesPool.TryGetValue(path, out var audioSource))
        {
            return audioSource;
        }

        return null;
    }

    private WXAudioSource GetWXBGMSourceFromPool(string path)
    {
        if (!isIosPlatform)
            return null;
        if (_wxBgmSourcesPool.TryGetValue(path, out var audioSource))
        {
            return audioSource;
        }

        return null;
    }
        
#endif
    }
}
