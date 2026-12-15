using System.Collections.Generic;
using UnityEngine;

namespace SP.Framework
{
    [DisallowMultipleComponent]
    public class UIEffect : BaseSortingOrder
    { 
        public ParticleSystem RootParticle { get; private set; }
        public string ShowUIName;
        private bool inited;
        private Renderer[] effectsArray;
        private List<int> originOrderList;
        private ParticleSystem[] particles;

        private void Awake()
        {
            Init();
        }

        public void Init()
        {
            if (inited)
            {
                return;
            }

            RootParticle = transform.GetChild(0).GetComponent<ParticleSystem>();

            effectsArray = transform.GetComponentsInChildren<Renderer>(true);
            if (!ReferenceEquals(null, effectsArray) && effectsArray.Length > 0)
            {
                int length = effectsArray.Length;
                originOrderList = new List<int>(length);
                for (int i = 0; i < length; i++)
                {
                    originOrderList.Add(effectsArray[i].sortingOrder);
                }
            } 
            inited = true;  
            SetUIData();
        }

        private void SetUIData()
        {
            List<BaseUI> bases = ManagerCenter.UiMgr.GetShowUIList();
            foreach(BaseUI baseUI in bases)
            {
                if(baseUI.name == ShowUIName)
                {
                    SetSortingOrderByObj(baseUI.BaseCanvas.sortingOrder);
                    break;
                } 
            }
        }

        internal override void SetSortingOrder(int uiOrder)
        {
            if (!inited)
            {
                Init();
            }

            if (!ReferenceEquals(effectsArray, null))
            {
                int length = effectsArray.Length;
                for (int i = 0; i < length; i++)
                {
                    effectsArray[i].sortingOrder = originOrderList[i] + uiOrder + (int)orderLevel;
                }
            }
        }

        public void SetSortingOrderByObj(int uiOrder)
        {
            if (!inited)
            {
                Init();
            }

            if (!ReferenceEquals(effectsArray, null))
            {
                int length = effectsArray.Length;
                for (int i = 0; i < length; i++)
                {
                    effectsArray[i].sortingOrder = originOrderList[i] + uiOrder + (int)orderLevel;
                }
            }
        }

        public void SetEffectSortingOrder(int sortingOrder)
        {
            if (!inited)
            {
                Init();
            }

            if (!ReferenceEquals(effectsArray, null))
            {
                int length = effectsArray.Length;
                for (int i = 0; i < length; i++)
                {
                    effectsArray[i].sortingOrder = sortingOrder + (int)orderLevel;
                }
            }
        }

        public void Play(bool forceUpdate = true)
        {
            if (RootParticle)
            {
                if (forceUpdate)
                {
                    RootParticle.Play();
                }
                else
                {
                    if (IsPlaying())
                    {
                        return;
                    }

                    RootParticle.Play();
                }
            }
        }

        public void Clear()
        {
            if (RootParticle)
            {
                RootParticle.Clear();
            }
        }

        public void Stop()
        {
            if (RootParticle)
            {
                RootParticle.Stop();
            }
        }

        public void Pause()
        {
            if (RootParticle)
            {
                RootParticle.Pause();
            }
        }

        public bool IsPlaying()
        {
            if (RootParticle)
            {
                return RootParticle.isPlaying;
            }

            return false;
        }

        /// <summary>
        /// 设置粒子速度
        /// </summary>
        public void SetTimeScale(float timeScale)
        {
            if (RootParticle)
            {
                if (ReferenceEquals(particles, null))
                {
                    particles = RootParticle.transform.GetComponentsInChildren<ParticleSystem>(true);
                }

                var main = RootParticle.main;
                main.simulationSpeed = timeScale;
                int len = particles.Length;
                for (int i = 0; i < len; i++)
                {
                    main = particles[i].main;
                    main.simulationSpeed = timeScale;
                }
            }
        }

        /// <summary>
        /// 获取粒子持续时间，返回-1为循环粒子
        /// </summary>
        public float GetDuration()
        {
            if (ReferenceEquals(particles, null))
            {
                particles = RootParticle.transform.GetComponentsInChildren<ParticleSystem>(true);
            }

            float maxDuration = 0;
            foreach (var ps in particles)
            {
                if (ps.emission.enabled)
                {
                    if (ps.main.loop)
                    {
                        return -1f;
                    }

                    float dunration = ps.main.duration;
                    if (dunration > maxDuration)
                    {
                        maxDuration = dunration;
                    }
                }
            }

            return maxDuration;
        }
        public enum UIBase
        {
            None,
            MainUI,
        }
    }
}