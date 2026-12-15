using SP.Base;
using UnityEngine;
using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;

namespace SP.Framework
{
    public class KeyCodeEvent
    {
        public KeyCode keyCode;
        public Action action;

        public KeyCodeEvent(KeyCode keyCode, Action action)
        {
            this.keyCode = keyCode;
            this.action = action;
        }
    }

    public class MouseButtonEvent
    {
        public int mouse;
        public Action action;

        public MouseButtonEvent(int mouse, Action action)
        {
            this.mouse = mouse;
            this.action = action;
        }
    }

    public class InputManager : IManager, IUpdateable, ICleanable
    {
        private List<KeyCodeEvent> keyCodeEvents = new List<KeyCodeEvent>();
        private List<MouseButtonEvent> mouseButtonEvents = new List<MouseButtonEvent>();

        async UniTask IUpdateable.Update()
        {
#if UNITY_EDITOR
            for (int i = 0; i < keyCodeEvents.Count; i++)
            {
                var e = keyCodeEvents[i];
                if (Input.GetKeyDown(e.keyCode))
                {
                    e.action?.Invoke();
                }
            }
#endif
            for (int i = 0; i < mouseButtonEvents.Count; i++)
            {
                var e = mouseButtonEvents[i];
                if (Input.GetMouseButtonDown(e.mouse))
                {
                    e.action?.Invoke();
                }
            }
        }

        public void AddKeyCodeEvent(KeyCode keyCode, Action action)
        {
#if UNITY_EDITOR
            var e = new KeyCodeEvent(keyCode, action);
            keyCodeEvents.Add(e);
#endif
        }

        public void AddMouseButtonEvent(int mouse, Action action)
        {
            var e = new MouseButtonEvent(mouse, action);
            mouseButtonEvents.Add(e);
        }

        public void Clear()
        {
            keyCodeEvents.Clear();
            mouseButtonEvents.Clear();
        }
    }
}