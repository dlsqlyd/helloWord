using System;
using UnityEngine;

namespace DH.UNet
{
    public class WebsocketServiceManager: MonoBehaviour
    {
        internal WebSocketService WebSocketService { get; private set; }


        private static WebsocketServiceManager instance = null;

        public static WebsocketServiceManager Instance
        {
            get
            {
                if (instance == null)
                {
                    GameObject obj = new GameObject("WebsocketServiceManager");
                    instance = obj.AddComponent<WebsocketServiceManager>();
                }
                return instance;
            }
        }
        
        private void Awake()
        {
            WebSocketService = new WebSocketService();
            
            DontDestroyOnLoad(gameObject);
        }

        private void Start()
        {
            
        }

        private void OnDestroy()
        {
            instance = null;
        }

        private void Update()
        {
            WebSocketService.Update();
        }
    }
}