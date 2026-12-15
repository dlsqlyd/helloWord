using System;
using System.Collections.Generic;
using DH.NativeCore;
using DH.NativeCore.Platform;
using DHFramework;
using Facebook.MiniJSON;
using UnityEditor;
using UnityEngine;

namespace DHEditor.DHLogin
{
    public class ChangeDevAccountEditor : EditorWindow
    {
        private const string ULogin_Auto_Login_Key = "ULogin_Auto_Login_Key";
        private const string AvailableDevAccountIDs_Key = "AvailableDevAccountIDs";
        
        private string currentAccount = "null";
        private string customAccount = "";
        private string Shumei = "";
        internal const string OnceDroidHangID_Key = "DroidHang_Once_ShuMeiID";

        private List<string> devAccountItems;
        private List<string> pendingDeleteItems = new List<string>();
        
        [MenuItem("Tools/DHU3DCore/ULogin Account Change")]
        public static void ShowChangeDevAccountWindow()
        {
            EditorWindow.GetWindow(typeof(ChangeDevAccountEditor));
        }

        private void OnEnable()
        {
            devAccountItems = new List<string>();
            
            currentAccount = PlayerPrefs.GetString(DeviceUtility.CurrentDevAccountID_Key, "");
            if (string.IsNullOrEmpty(currentAccount))
            {
                currentAccount = DHUtility.Format("2DH{0}", SystemInfo.deviceUniqueIdentifier.Replace('-', 'D'));
                devAccountItems.Add(currentAccount);
            }

            var availableDevAccountIDsJson = PlayerPrefs.GetString(AvailableDevAccountIDs_Key, "");
            if (!string.IsNullOrEmpty(availableDevAccountIDsJson))
            {
                var jsonObjList = Json.Deserialize(availableDevAccountIDsJson) as List<object>;
                foreach (var jsonObj in jsonObjList)
                {
                    devAccountItems.Add(jsonObj.ToString());
                }
            }
            
            Shumei = PlayerPrefs.GetString("ShuMeiID");
            //Debug.Log("=== Start ChangeDevAccountEditor ===");
        }

        private void OnDisable()
        {
            //Debug.Log("=== End ChangeDevAccountEditor ===");
        }

        private void OnGUI()
        {
            GUILayout.Label ("Current Dev Account", EditorStyles.boldLabel);
            
            GUILayout.BeginHorizontal();
            GUILayout.TextField(currentAccount, new GUILayoutOption[]{GUILayout.Width(300)});
            if (GUILayout.Button("New", new GUILayoutOption[]{ GUILayout.Width(100) }))
            {
                CreateNewDevAccountId();
            }

            GUILayout.Space(10);
            
            if (GUILayout.Button("Clear All", new GUILayoutOption[] {GUILayout.Width(100)}))
            {
                devAccountItems.Clear();

                currentAccount = DHUtility.Format("2DH{0}", SystemInfo.deviceUniqueIdentifier.Replace('-', 'D'));
                devAccountItems.Add(currentAccount);
                
                PlayerPrefs.SetString(AvailableDevAccountIDs_Key, "");
                PlayerPrefs.SetString(DeviceUtility.CurrentDevAccountID_Key, "");
                
                PlayerPrefs.SetString(ULogin_Auto_Login_Key, "");

                PlayerPrefs.Save();
            }

            GUILayout.EndHorizontal();

            if (DeviceUtility.EnableOnceDHIdForInstall)
            {
                GUILayout.Space(10);
                GUILayout.Space(10);

                GUILayout.Label("Current Once Account", EditorStyles.boldLabel);
                GUILayout.BeginHorizontal();

                var onceId = PlayerPrefs.GetString(OnceDroidHangID_Key, "");
                GUILayout.TextField(onceId, new GUILayoutOption[] {GUILayout.Width(300)});
                if (GUILayout.Button("ClearOnce", new GUILayoutOption[] {GUILayout.Width(100)}))
                {
                    PlayerPrefs.SetString(OnceDroidHangID_Key, "");
                    PlayerPrefs.Save();
                }

                GUILayout.EndHorizontal();
            }

            GUILayout.Space(10);

            #region Custom Dev Account
            
            GUILayout.Label ("Custom Create Dev Account", EditorStyles.boldLabel);
            GUILayout.BeginHorizontal();
            
            customAccount = GUILayout.TextField(customAccount, new GUILayoutOption[]{GUILayout.Width(300)});
            if (GUILayout.Button("Create", new GUILayoutOption[]{ GUILayout.Width(100) }))
            {
                if (!string.IsNullOrEmpty(customAccount))
                {
                    SaveCreateNewDevAccountId(customAccount);
                }
            }
            
            GUILayout.EndHorizontal();
            
            #endregion

            GUILayout.Space(10);
            GUILayout.Label ("Other Dev Account", EditorStyles.boldLabel);
            GUILayout.BeginVertical();

            pendingDeleteItems.Clear();
            foreach (var devAccountItem in devAccountItems)
            {
                GUILayout.BeginHorizontal();
                GUILayout.TextField(devAccountItem, new GUILayoutOption[] {GUILayout.Width(300)});
                GUILayout.Space(5);
                if (GUILayout.Button("Use", new GUILayoutOption[] {GUILayout.Width(100)}))
                {
                    UseNewDevAccountId(devAccountItem);
                }
                
                GUILayout.Space(5);
                if (GUILayout.Button("Delete", new GUILayoutOption[] {GUILayout.Width(100)}))
                {
                    pendingDeleteItems.Add(devAccountItem);
                }

                GUILayout.EndHorizontal();
            }

            DeleteDevAccountId();
            
            GUILayout.EndVertical();
            
            GUILayout.Space(10);
            GUILayout.Label ("Shumei", EditorStyles.boldLabel);
            GUILayout.BeginVertical();
            
            GUILayout.BeginHorizontal();
            GUILayout.TextField(Shumei, new GUILayoutOption[] {GUILayout.Width(300)});
            GUILayout.Space(5);
            if (GUILayout.Button("ClearShumei", new GUILayoutOption[] {GUILayout.Width(100)}))
            {
                PlayerPrefs.SetString("ShuMeiID", "");
                PlayerPrefs.Save();
                Shumei = PlayerPrefs.GetString("ShuMeiID", "");
            }

            GUILayout.EndHorizontal();
            
            
            
            GUILayout.EndVertical();
        }

        private void CreateNewDevAccountId()
        {
            string newAccountId = DHUtility.Format("2DH{0}", Guid.NewGuid().ToString());
            SaveCreateNewDevAccountId(newAccountId.Replace('-', 'D'));
        }

        private void SaveCreateNewDevAccountId(string newAccountId)
        {
            if (devAccountItems.Count > 10)
            {
                Debug.LogError("AvailableDevAccountID : Max Size " + devAccountItems.Count);
                return;
            }

            if (devAccountItems.Contains(newAccountId))
            {
                return;
            }
            
            devAccountItems.Add(newAccountId);

            SaveDevAccountItems();
            
            Debug.Log("Create new dev account id : " + newAccountId);
        }

        private void SaveDevAccountItems()
        {
            if (devAccountItems == null)
            {
                return;
            }
            
            string jsonData = Json.Serialize(devAccountItems);
            
            //save to local
            PlayerPrefs.SetString(AvailableDevAccountIDs_Key, jsonData);
            PlayerPrefs.Save();
        }
        
        private void UseNewDevAccountId(string accountItem)
        {
            if (currentAccount == accountItem)
            {
                return;
            }
            
            currentAccount = accountItem;
            
            PlayerPrefs.SetString(ULogin_Auto_Login_Key, "");
            
            //save to local
            PlayerPrefs.SetString(DeviceUtility.CurrentDevAccountID_Key, currentAccount);
            PlayerPrefs.Save();
            
            //Editor模式下清除Shumei
            PlayerPrefs.SetString("ShuMeiID", "");
            PlayerPrefs.Save();
            Shumei = PlayerPrefs.GetString("ShuMeiID", "");
        }

        private void DeleteDevAccountId()
        {
            if (pendingDeleteItems.Count < 1)
            {
                return;
            }
            
            foreach (var deleteItem in pendingDeleteItems)
            {
                if (currentAccount == deleteItem)
                {
                    continue;
                }
                    
                devAccountItems.Remove(deleteItem);
            }
            pendingDeleteItems.Clear();
            
            SaveDevAccountItems();

        }
        
    }
}