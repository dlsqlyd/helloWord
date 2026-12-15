using SP.Base;
using UnityEngine;
using System.Collections.Generic;

namespace SP.Framework
{
    public partial class SoundManager : IManager, ICleanable
    {
#if !UNITY_WEBGL && !WECHAT_MINI
        public class SoundEffect
        {
            public string path;
            public AudioSource source;
            public int sId;

            public SoundEffect(string path, AudioSource source)
            {
                this.path = path;
                this.source = source;
            }
        }
#endif

        private const string bgmSaveKey = "SoundManager.bgmSaveKey";  // 背景
        private const string effectSaveKey = "SoundManager.effectSaveKey";  // 音效
        private const string bgmPath = "sound/music/bgm_town.mp3"; // 主界面
        private const string arenaBgmPath = "sound/music/bgm_arena.mp3"; // 战斗界面
        private const string loginBgmPath = "sound/music/bgm_login.mp3"; // 登录界面
        private const int effectCacheMax = 16;  // 音效缓存数量
        private string CurBgmPath = "";

        private bool battleEffectStop;
        /// <summary>
        /// 是否暂停战斗音效
        /// </summary>
        /// <value></value>
        public bool BattleEffectStop
        {
            get
            {
                return battleEffectStop;
            }
            set
            {
                battleEffectStop = value;
                if (battleEffectStop)
                {
#if !UNITY_WEBGL && !WECHAT_MINI
                    foreach (var effect in playingList)
                    {
                        if (IsBattleEffect(effect.path))
                        {
                            effect.source.volume = 0;
                        }
                    }
#else
                    //TODO
#endif
                }
            }
        }

        private GameObject soundRoot;
        private AudioListener listener;
#if !UNITY_WEBGL && !WECHAT_MINI
        private AudioSource bgmSource;
        private List<SoundEffect> cacheList;  // 缓存音效列表
        private List<SoundEffect> playingList;  // 正在播放的音效列表
        private AudioClip bgmClip;
#else
        //TODO
#endif
        private bool inited;

        public void Init()
        {
            soundRoot = new GameObject("RE.SoundManager");
            GameObject.DontDestroyOnLoad(soundRoot);
            listener = soundRoot.AddComponent<AudioListener>();

#if !UNITY_WEBGL && !WECHAT_MINI
            cacheList = new List<SoundEffect>();
            playingList = new List<SoundEffect>();

            bgmSource = soundRoot.AddComponent<AudioSource>();
#else
            InitForWx();
#endif

            inited = true;
        }

        public void SaveBgmVolume(int value)
        {
            DHUnityUtil.PlayerPrefs.SetInt(bgmSaveKey, (int)value);
        }

        public void SaveEffectVolume(int value)
        {
            DHUnityUtil.PlayerPrefs.SetInt(effectSaveKey, (int)value);
        }

        public int GetBgmVolume()
        {
            return DHUnityUtil.PlayerPrefs.GetInt(bgmSaveKey, 100);
        }

        public int GetEffectVolume()
        {
            return DHUnityUtil.PlayerPrefs.GetInt(effectSaveKey, 100);
        }


        public void RefreshBgmVolume()
        {
#if !UNITY_WEBGL && !WECHAT_MINI
            float volume = GetBgmVolume();

            bgmSource.volume = volume / 100f;
#else
            OnBgmVolumeChanged();
#endif
        }

        public void RefreshEffectVolume()
        {
#if !UNITY_WEBGL && !WECHAT_MINI
            foreach (var effect in playingList)
            {
                float volume = GetEffectVolume();
                effect.source.volume = volume / 100f;
            }
#else
            OnBattleEffectVolumeChanged();
#endif
        }

        /// <summary>
        /// 播放主界面背景音乐
        /// </summary>
        public void PlayMainBgm()
        {
            PlayBgm(bgmPath);
        }

        /// <summary>
        /// 播放战斗背景音乐
        /// </summary>
        public void PlayBattleBgm()
        {
            PlayBgm(arenaBgmPath);
        }

        /// <summary>
        /// 播放登录背景音乐
        /// </summary>
        public void PlayLoginBgm()
        {
            PlayBgm(loginBgmPath);
        }

        private void PlayBgm(string path)
        {
            if (!inited || string.IsNullOrEmpty(path))
                return;

            if (CurBgmPath == path)
                return;
            CurBgmPath = path;

#if !UNITY_WEBGL && !WECHAT_MINI
            if (bgmClip)
            {
                bgmSource.Stop();
                ManagerCenter.ResMgr.Release(bgmClip);
                bgmClip = null;
            }
            ManagerCenter.ResMgr.LoadAssetAsync<AudioClip>(path, (audioClip) =>
            {
                if (!inited || CurBgmPath != path)
                {
                    if (audioClip)
                        ManagerCenter.ResMgr.Release(audioClip);
                    return;
                }

                if (!audioClip)
                {
                    CurBgmPath = "";
                    Debug.LogError($"背景音乐加载失败 path={path}");
                    return;
                }

                RefreshBgmVolume();

                bgmClip = audioClip;
                bgmSource.clip = audioClip;
                bgmSource.loop = true;
                bgmSource.Play();
            });
#else
            PlayBgmForWx(path);
#endif
        }

        /// <summary>
        /// 播放战斗音效
        /// </summary>
        /// <param name="effectName"></param>
        public void PlayBattleEffect(string effectName)
        {
            if (string.IsNullOrEmpty(effectName))
            {
                return;
            }

            var effectPath = $"sound/sfx/battle/{effectName}.mp3";
            PlayEffect(effectPath);
        }

        public void LoadEffect(string effectPath)
        {
#if !UNITY_WEBGL && !WECHAT_MINI
#else
            PlayEffectForWx(effectPath, 1);
#endif
        }

        /// <summary>
        /// 播放音效
        /// </summary>
        /// <param name="effect"></param>
        public void PlayEffect(string effectPath)
        {
            // if (battleEffectStop && IsBattleEffect(effectPath))
            // {
            //     return;
            // }
#if !UNITY_WEBGL && !WECHAT_MINI
            for (int i = 0; i < cacheList.Count; i++)
            {
                var cacheEffect = cacheList[i];
                if (cacheEffect.path == effectPath)
                {
                    cacheList.RemoveAt(i);
                    PlayEffect(cacheEffect);
                    return;
                }
            }

            AudioSource source = soundRoot.AddComponent<AudioSource>();
            ManagerCenter.ResMgr.LoadAssetAsync<AudioClip>(effectPath, (clip =>
            {
                if (source == null || clip == null)
                    return;
                source.clip = clip;
                source.loop = false;
                var effect = new SoundEffect(effectPath, source);
                PlayEffect(effect);
            }));
            

#else
            PlayEffectForWx(effectPath);
#endif
        }

#if !UNITY_WEBGL && !WECHAT_MINI
        private void PlayEffect(SoundEffect effect)
        {
            effect.source.volume = (float)GetEffectVolume() / 100f;
            effect.source.Play();

            playingList.Add(effect);
            if (effect.source.clip == null)
            {
                Debug.LogError("====PlayEffect error!");
                return;
            }

            float length = effect.source.clip.length;
            effect.sId = RETime.Instance.CreateSchedule(() =>
            {
                if (cacheList.Count == effectCacheMax)
                {
                    var eff = cacheList[0];
                    ManagerCenter.ResMgr.Release(eff.source.clip);
                    Object.Destroy(eff.source);
                    cacheList.RemoveAt(0);
                }

                effect.source.Stop();
                playingList.Remove(effect);
                cacheList.Add(effect);

                RETime.Instance.UnSchedule(effect.sId);
                effect.sId = 0;
            }, length, false);
        }
#endif

        private bool IsBattleEffect(string path)
        {
            return path.StartsWith("sound/sfx/battle");
        }

        public void Clear()
        {
            if (!inited)
            {
                return;
            }
#if !UNITY_WEBGL && !WECHAT_MINI
            if (bgmClip)
            {
                bgmSource.Stop();
                ManagerCenter.ResMgr.Release(bgmClip);
                bgmClip = null;
            }
#endif
            CurBgmPath = "";
#if !UNITY_WEBGL && !WECHAT_MINI
            foreach (var effect in playingList)
            {
                if (effect.sId > 0)
                {
                    RETime.Instance.UnSchedule(effect.sId);
                }

                effect.source.Stop();
                ManagerCenter.ResMgr.Release(effect.source.clip);
            }

            foreach (var effect in cacheList)
            {
                ManagerCenter.ResMgr.Release(effect.source.clip);
            }

            playingList.Clear();
            cacheList.Clear();
#else
            ClearForWx();
#endif
            GameObject.Destroy(soundRoot);

            inited = false;
        }
    }
}
