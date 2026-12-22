#if false  // [disabled] 依赖 AssetGraph/WeChatWASM/ToolSet 的旧打包工具，已整体注解
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEngine;
using UnityEngine.AssetGraph;
using V1=AssetBundleGraph;
using Model=UnityEngine.AssetGraph.DataModel.Version2;

namespace DH.Asset.Editor.CustomNode
{
  	[UnityEngine.AssetGraph.CustomNode("Load Assets/文件夹过滤加载器", 10)]
	public class CustomFileLoaderBySearch : Node, Model.NodeDataImporter {

        [Serializable]
        private class SearchFilter
        {
	        [SerializeField] public string filterPattern;
	        [SerializeField] public string extension;
	        [SerializeField] public bool isFolder;
	        [SerializeField] public int depth = 1;

            public void OnGUI(NodeGUI node) {
	            var newPattern = GUILayout.TextField(filterPattern);
                if (!string.Equals(newPattern, filterPattern, StringComparison.Ordinal)) {
	                filterPattern = newPattern;
                }

                if (!isFolder)
                {
	                var newExtension = GUILayout.TextField(extension);
	                if (!string.Equals(newExtension, extension, StringComparison.Ordinal)) {
		                extension = newExtension;
	                }
                }

                isFolder = GUILayout.Toggle(isFolder, "Is Folder");

                if (isFolder)
                {
	                GUILayout.Label("Depth");

	                string depthStr = depth.ToString();
	                var newDepth = GUILayout.TextField(depthStr);

	                if (!string.Equals(depthStr, newDepth, StringComparison.Ordinal))
	                {
		                int.TryParse(newDepth, out depth);
	                }
                }
            }

            public SearchFilter(SearchFilter p) {
	            filterPattern = p.filterPattern;
	            extension = p.extension;
            }

            public SearchFilter()
            {

            }
        }

        [SerializeField] private SerializableMultiTargetString loadPath;
        [SerializeField] private SerializableMultiTargetString loadPathGuid;
        [SerializeField] private List<SearchFilter> searchPatterns;


        [SerializeField] private bool respondToAssetChange;

		public override string ActiveStyle {
			get {
				return "node 0 on";
			}
		}

		public override string InactiveStyle {
			get {
				return "node 0";
			}
		}

		public override string Category {
			get {
				return "Load";
			}
		}

		public override Model.NodeOutputSemantics NodeInputType {
			get {
				return Model.NodeOutputSemantics.None;
			}
		}

		public string LoadPath
		{
			get { return loadPath[EditorUserBuildSettings.activeBuildTarget]; }
			set
			{
				loadPath[EditorUserBuildSettings.activeBuildTarget] = value;
				loadPathGuid[EditorUserBuildSettings.activeBuildTarget] = AssetDatabase.AssetPathToGUID(value);
			}
		}

		public CustomFileLoaderBySearch() {}
        public CustomFileLoaderBySearch(string path) {
            var normalizedPath = NormalizeLoadPath (path);
            var loadPath = FileUtility.PathCombine (Model.Settings.Path.ASSETS_PATH, normalizedPath);
            var guid = AssetDatabase.AssetPathToGUID (loadPath);

            this.loadPath = new SerializableMultiTargetString(normalizedPath);
            loadPathGuid = new SerializableMultiTargetString (guid);

            respondToAssetChange = false;
        }

		public override void Initialize(Model.NodeData data) {
            if (loadPath == null) {
                loadPath = new SerializableMultiTargetString();
            }
            if (loadPathGuid == null) {
                loadPathGuid = new SerializableMultiTargetString();
            }

            respondToAssetChange = false;

			data.AddDefaultOutputPoint();
		}

		public void Import(V1.NodeData v1, Model.NodeData v2) {
			loadPath = new SerializableMultiTargetString(v1.LoaderLoadPath);
            loadPathGuid = new SerializableMultiTargetString();
            foreach (var v in loadPath.Values) {
                var loadPath = FileUtility.PathCombine (Model.Settings.Path.ASSETS_PATH, v.value);
                loadPathGuid [v.targetGroup] = AssetDatabase.AssetPathToGUID (loadPath);
            }
		}

		public override Node Clone(Model.NodeData newData) {
			var newNode = new CustomFileLoaderBySearch();
            newNode.loadPath = new SerializableMultiTargetString(loadPath);
            newNode.loadPathGuid = new SerializableMultiTargetString(loadPathGuid);
            newNode.respondToAssetChange = respondToAssetChange;

            newNode.searchPatterns = new List<SearchFilter> ();
            foreach (var p in searchPatterns) {
                newNode.searchPatterns.Add (new SearchFilter (p));
            }

			newData.AddDefaultOutputPoint();
			return newNode;
		}

        private void CheckAndCorrectPath(BuildTarget target) {
            var loadPath = GetLoadPath (target);
            var pathFromGuid = AssetDatabase.GUIDToAssetPath (loadPathGuid[target]);

            // fix load path from guid (adopting folder rename)
            if (!AssetDatabase.IsValidFolder (loadPath)) {
                if (!string.IsNullOrEmpty (pathFromGuid)) {
                    if (this.loadPath.ContainsValueOf (target)) {
                        this.loadPath [target] = NormalizeLoadPath (pathFromGuid);
                    } else {
                        this.loadPath.DefaultValue = NormalizeLoadPath (pathFromGuid);
                    }
                }
            }
            // if folder is valid and guid is invalid, reflect folder to guid
            else {
                if (string.IsNullOrEmpty (pathFromGuid)) {
                    if (this.loadPath.ContainsValueOf (target)) {
                        loadPathGuid [target] = AssetDatabase.AssetPathToGUID (loadPath);
                    } else {
                        loadPathGuid.DefaultValue = AssetDatabase.AssetPathToGUID (loadPath);
                    }
                }
            }
        }

		public override bool OnAssetsReimported(
			Model.NodeData nodeData,
			AssetReferenceStreamManager streamManager,
			BuildTarget target,
            AssetPostprocessorContext ctx,
            bool isBuilding)
		{
            if (isBuilding && !respondToAssetChange) {
                return false;
            }

            CheckAndCorrectPath (target);
            foreach (var path in ctx.MovedFromAssetPaths) {
	            if (!IsIgnored(path)) {
		            return true;
	            }
            }

            foreach (var path in ctx.DeletedAssetPaths) {
	            if (!IsIgnored(path)) {
		            return true;
	            }
            }

            foreach (var path in ctx.ImportedAssetPaths) {
	            if (!IsIgnored(path)) {
		            return true;
	            }
            }

			return false;
		}

		private bool IsIgnored(string path)
		{
			foreach (var item in searchPatterns)
			{
				if (!path.Contains(item.filterPattern))
				{
					return true;
				}

				var extension = item.extension.Split('.');
				if (extension.Length < 2)
				{
					return true;
				}

				var end = "." + extension[1];
				if (!path.EndsWith(end))
				{
					return true;
				}

				return false;
			}

			return false;
		}

        public static string NormalizeLoadPath(string path) {
            if(!string.IsNullOrEmpty(path)) {
                var dataPath = Application.dataPath;
                if(dataPath == path) {
                    path = string.Empty;
                } else {
                    var index = path.IndexOf(dataPath);
                    if (index >= 0) {
                        path = path.Substring (dataPath.Length + index);
                        if (path.IndexOf ('/') == 0) {
                            path = path.Substring (1);
                        }
                    } else if(path.StartsWith (Model.Settings.Path.ASSETS_PATH)) {
                        path = path.Substring (Model.Settings.Path.ASSETS_PATH.Length);
                    }
                }
            }
            return path;
        }

		public override void OnInspectorGUI(NodeGUI node, AssetReferenceStreamManager streamManager, NodeGUIEditor editor, Action onValueChanged) {

			if (loadPath == null) {
				return;
			}

			EditorGUILayout.HelpBox("加载指定名称文件夹下指定后缀的文件", MessageType.Info);
			editor.UpdateNodeName(node);

			GUILayout.Space(10f);

            var bRespondAP = EditorGUILayout.ToggleLeft ("资源改变时是否自动更新", respondToAssetChange);
            if (bRespondAP != respondToAssetChange) {
                using (new RecordUndoScope ("Remove Target Load Path Settings", node, true)) {
                    respondToAssetChange = bRespondAP;
                    onValueChanged();
                }
            }

            GUILayout.Space(4f);

            //Show target configuration tab
			editor.DrawPlatformSelector(node);
			using (new EditorGUILayout.VerticalScope(GUI.skin.box)) {
				var disabledScope = editor.DrawOverrideTargetToggle(node, loadPath.ContainsValueOf(editor.CurrentEditingGroup), (bool b) => {
					using(new RecordUndoScope("Remove Target Load Path Settings", node, true)) {
						if(b) {
                            loadPath[editor.CurrentEditingGroup] = loadPath.DefaultValue;
                            loadPathGuid[editor.CurrentEditingGroup] = loadPathGuid.DefaultValue;
						} else {
							loadPath.Remove(editor.CurrentEditingGroup);
                            loadPathGuid.Remove(editor.CurrentEditingGroup);
						}
						onValueChanged();
					}
				});

				using (disabledScope) {
					var path = loadPath[editor.CurrentEditingGroup];
					EditorGUILayout.LabelField("Load Path:");

					string newLoadPath = null;

                    newLoadPath = editor.DrawFolderSelector (Model.Settings.Path.ASSETS_PATH, "Select Asset Folder",
                        path,
                        FileUtility.PathCombine(Model.Settings.Path.ASSETS_PATH, path),
                        (string folderSelected) => { return NormalizeLoadPath(folderSelected); }
                    );

                    var dirPath = Path.Combine(Model.Settings.Path.ASSETS_PATH,newLoadPath);

					if (newLoadPath != path) {
						using(new RecordUndoScope("Load Path Changed", node, true)){
							loadPath[editor.CurrentEditingGroup] = newLoadPath;
                            loadPathGuid [editor.CurrentEditingGroup] = AssetDatabase.AssetPathToGUID (dirPath);
							onValueChanged();
						}
					}

					bool dirExists = Directory.Exists(dirPath);

					GUILayout.Space(10f);

					using (new EditorGUILayout.HorizontalScope()) {
						using(new EditorGUI.DisabledScope(string.IsNullOrEmpty(newLoadPath)||!dirExists))
						{
							GUILayout.FlexibleSpace();
							if(GUILayout.Button("Highlight in Project Window", GUILayout.Width(180f))) {
								// trailing is "/" not good for LoadMainAssetAtPath
								if(dirPath[dirPath.Length-1] == '/') {
									dirPath = dirPath.Substring(0, dirPath.Length-1);
								}
								var obj = AssetDatabase.LoadMainAssetAtPath(dirPath);
								EditorGUIUtility.PingObject(obj);
							}
						}
					}

					if(!dirExists) {
						var parentDirPath = Path.GetDirectoryName(dirPath);
						bool parentDirExists = Directory.Exists(parentDirPath);
						if(parentDirExists) {
							EditorGUILayout.LabelField("Available Directories:");
							string[] dirs = Directory.GetDirectories(parentDirPath);
							foreach(string s in dirs) {
								EditorGUILayout.LabelField(s);
							}
						}
					}
				}
			}

            GUILayout.Space(8f);
            DrawSearchPatterns(node, onValueChanged);
		}

		private void DrawSearchPatterns(NodeGUI node, Action onValueChanged)
		{
			var changed = false;
			using (new EditorGUILayout.VerticalScope(GUI.skin.box)) {
				GUILayout.Label("文件夹名称与文件后缀");
                SearchFilter removingItem = null;
                foreach (var p in searchPatterns) {
                    using(new GUILayout.HorizontalScope() ) {
                        if (GUILayout.Button ("-", GUILayout.Width (30))) {
                            removingItem = p;
                        }
                        EditorGUI.BeginChangeCheck();
                        p.OnGUI(node);
                        if (EditorGUI.EndChangeCheck()) {
                            changed = true;
                        }
                    }
                }
                if (removingItem != null) {
                    searchPatterns.Remove (removingItem);
                    changed = true;
                }
				if (GUILayout.Button("+")) {
                    searchPatterns.Add(new SearchFilter());
                    changed = true;
				}
			}
			if (changed && onValueChanged != null) {
				using (new RecordUndoScope("Ignored Patterns Changed", node, true)) {
					onValueChanged();
				}
			}
		}

		public override void Prepare (BuildTarget target,
			Model.NodeData node,
			IEnumerable<PerformGraph.AssetGroups> incoming,
			IEnumerable<Model.ConnectionData> connectionsToOutput,
			PerformGraph.Output Output)
		{
            CheckAndCorrectPath (target);

			ValidateLoadPath(
				loadPath[target],
				GetLoaderFullLoadPath(target),
				() => {
					//can be empty
					//throw new NodeException(node.Name + ": Load Path is empty.", node);
				},
				() => {
					throw new NodeException(
                        "Directory not found: " + GetLoaderFullLoadPath(target),
                        "Select a valid directory.", node);
				}
			);

			Load(target, node, connectionsToOutput, Output);
		}

	    string GetRegularPath(string path)
		{
			if (path == null)
			{
				return null;
			}

			return path.Replace('\\', '/');
		}

		void Load (BuildTarget target,
			Model.NodeData node,
			IEnumerable<Model.ConnectionData> connectionsToOutput,
			PerformGraph.Output Output)
		{

			if(connectionsToOutput == null || Output == null) {
				return;
			}

			var outputSource = new List<AssetReference>();

			var basePath = GetRegularPath(Path.GetFullPath(".") + "/");
			foreach (var pattern in searchPatterns)
			{
				if (!pattern.isFolder && string.IsNullOrEmpty(pattern.extension))
				{
					continue;
				}

				var relativePath = pattern.filterPattern.StartsWith("/")
					? $"{loadPath[target]}{pattern.filterPattern}"
					: $"{loadPath[target]}/{pattern.filterPattern}";
				var absolutePath = GetRegularPath(Path.Combine(Application.dataPath, relativePath));

				if (!Directory.Exists(absolutePath))
                    continue;

                if (pattern.isFolder)
                {
                    IEnumerable<string> folders = new[] { absolutePath.Replace(basePath, string.Empty) };
                    for (var i = 0; i < pattern.depth; i++)
                        folders = folders.SelectMany(path => AssetDatabase.GetSubFolders(path)).ToArray();
                    foreach (var folder in folders)
                        outputSource.Add(AssetReferenceDatabase.GetReference(folder));
                }
                else
				{
					var files = Directory.GetFiles(absolutePath, pattern.extension, SearchOption.AllDirectories);
					foreach (var file in files)
					{
						var regularPath = GetRegularPath(file);
						var assetPath = regularPath.Replace(basePath, string.Empty);
						var r = AssetReferenceDatabase.GetReference(assetPath);
						outputSource.Add(r);
					}
				}
			}

			var output = new Dictionary<string, List<AssetReference>> {
				{"0", outputSource}
			};

			var dst = (connectionsToOutput == null || !connectionsToOutput.Any())?
				null : connectionsToOutput.First();
			Output(dst, output);
		}

		public static void ValidateLoadPath (string currentLoadPath, string combinedPath, Action NullOrEmpty, Action NotExist) {
			if (string.IsNullOrEmpty(currentLoadPath)) NullOrEmpty();
			if (!Directory.Exists(combinedPath)) NotExist();
		}

        private string GetLoadPath(BuildTarget g) {
            var path = loadPath [g];
            if (string.IsNullOrEmpty (path)) {
                return "Assets";
            } else {
                return FileUtility.PathCombine (Model.Settings.Path.ASSETS_PATH, path);
            }
        }

		private string GetLoaderFullLoadPath(BuildTarget g) {
			return FileUtility.PathCombine(Application.dataPath, loadPath[g]);
		}
	}
}

#endif  // [disabled]
