using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

using System.IO;
using System.Linq;
using System.Reflection;
using UnityEditor;

namespace DH.Asset.Editor
{
    public interface IProtoLuaEnv : IDisposable
    {
        void Init();

        void DoString(string code);
    }
    
    public class ProtoConverter
    {
        private static readonly string ProtoFilePath = Path.Combine(Path.GetFullPath("."), "Tools/proto");
        private static readonly string ProtoExtension = ".bytes"; //pb文件后缀名,bytes才会被unity当成AssetText处理

        private static readonly string
            ToolPath = Path.Combine(Path.GetFullPath("."), "Tools/proto/protoc"); //protoc.exe的存放路径

        private static readonly string Arguments = " -I=\"{0}\" --descriptor_set_out=\"{1}\" \"{2}\""; //参数
        private static readonly string PbBytesSavePath = Application.dataPath + "/GameAssets/ProtoBytes/";
        private static readonly string LuaMsgTypeSavePath = PbBytesSavePath + "LuaScript/ProtoMsgType.lua";

        private static IProtoLuaEnv CreateProtoLuaEnv()
        {
            var type = typeof(IProtoLuaEnv);
            var types = AppDomain.CurrentDomain.GetAssemblies()
                .SelectMany(s => s.GetTypes())
                .Where(p => type.IsAssignableFrom(p) && p != type);

            if (types.Count() == 0)
            {
                return null;
            }

            return Activator.CreateInstance(types.ElementAt(0)) as IProtoLuaEnv;
        }
        
        /// <summary>
        /// 编译proto文件
        /// </summary>
        /// <param name="filePath">文件绝对路径</param>
        /// <returns></returns>
        public static string ConvertProto(string filePath)
        {
            if (!Directory.Exists(PbBytesSavePath))
            {
                Directory.CreateDirectory(PbBytesSavePath);
            }

            var dir = new FileInfo(filePath).DirectoryName;
            string destFilePath = PbBytesSavePath + Path.GetFileNameWithoutExtension(filePath) +
                                  ProtoExtension;
            string argStr = string.Format(Arguments, dir, destFilePath, filePath);
            Debug.Log(argStr);
            CommandUtil.RunNormalCommand(ToolPath, argStr, null,false);

            return destFilePath;
        }

        [MenuItem("Tools/编译代码/编译Proto文件",priority = 3)]
        public static void ConvertAll()
        {
#if UNITY_STANDALONE_WIN
            return;
#endif
            string[] files = Directory.GetFiles(ProtoFilePath, "*.proto", SearchOption.AllDirectories);
            int count = files.Length;

            var luaEnv = CreateProtoLuaEnv();
            luaEnv?.Init();
            luaEnv?.DoString(@"allNames = {} 
                                print('begin generate lua code')");
            var msgTypeDir = Directory.GetParent(LuaMsgTypeSavePath).FullName;
            if (luaEnv != null && !Directory.Exists(msgTypeDir))
                Directory.CreateDirectory(msgTypeDir);

            List<string> pbBytesFiles = new List<string>();
            for (int i = 0; i < count; i++)
            {
                var pbBytesFilePath = ConvertProto(files[i]);
                var luaText = CreateLuaString(pbBytesFilePath);
                luaEnv?.DoString(luaText);
                EditorUtility.DisplayProgressBar("编译Proto文件", string.Format(files[i] + ":{0}/{1}", i, count),
                    (float) i / count);
            }

            luaEnv?.DoString(SaveLuaFile(LuaMsgTypeSavePath));
            luaEnv?.Dispose();

            EditorUtility.ClearProgressBar();
            AssetDatabase.Refresh();
            Debug.Log("Convert All Protos, Done!");
        }

        static private string CreateLuaString(string protoPath)
        {
            var lua =
                @"
                print('protoPath is " + protoPath + @"')
                print('create lua string')
                local pb = require 'pb'
                assert(pb.loadfile '" + protoPath + @"')
                print(tostring(pb))
                local function split(input, delimiter)
                    input = tostring(input)
                    delimiter = tostring(delimiter)
                    if (delimiter=='') then return false end
                    local pos,arr = 0, {}
                    -- for each divider found
                    for st,sp in function() return string.find(input, delimiter, pos, true) end do
                        table.insert(arr, string.sub(input, pos, st - 1))
                        pos = sp + 1
                    end
                    table.insert(arr, string.sub(input, pos))
                    return arr
                end
            
                local function unique(number)
                    for _,info in ipairs(allNames) do
                        if info.number == number then
                            return false
                        end
                    end

                    return true
                end
            
                for name, number, type in pb.fields 'MsgId' do
                    print(name, number)
                    if number > 0 and unique(number) then
                        table.insert(allNames, {number = number, name = name})
                    end
                end

                table.sort(allNames, function(a, b)
                    return a.number < b.number
                end)
            ";

            return lua;
        }

        static private string SaveLuaFile(string luaPath)
        {
            var lua =
                @"
                local output = 'local ProtoMsgType = {\n'

                output = output .. '    FromMsgId = {\n'
                for i, info in ipairs(allNames) do
	                output = output .. '        ' .. '[' .. info.number .. ']' .. ' = \'' .. info.name .. '\',\n'
                end
                output = output .. '    },\n'

                output = output .. '    FromMsgToId = {\n'
                for i, info in ipairs(allNames) do
	                output = output .. '        ' .. info.name .. ' = ' .. info.number .. ',\n'
                end
                output = output .. '    },\n'

                output = output .. '    FromMsgEnum = {\n'
                for i, info in ipairs(allNames) do
	                output = output .. '        ' .. 'req' .. info.name .. ' = \'' .. 'req' .. info.name .. '\',\n'
                    output = output .. '        ' .. 'rsp' .. info.name .. ' = \'' .. 'rsp' .. info.name .. '\',\n'
                end
                output = output .. '    },\n'

                output = output .. '}\n\n'
                output = output .. 'return ProtoMsgType'

                local file = assert(io.open('" + luaPath + @"', 'w'))
                file:write(output)
                file:close()

                -- print(output)
            ";

            return lua;
        }
    }
}
