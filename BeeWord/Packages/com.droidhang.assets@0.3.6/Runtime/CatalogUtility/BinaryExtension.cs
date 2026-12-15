using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using DHFramework;
using UnityEngine;

namespace DH.Asset
{
    public static class BinaryExtension
    {
        internal enum ObjectType
        {
            String,
            UInt16,
            UInt32,
            Int32,
            Hash128,
            Type,
            JsonObject
        }

        internal static void WriteArray(this BinaryWriter writer, IEnumerable<string> data)
        {
            writer.Write(data.Count());
            foreach (var item in data)
            {
                writer.Write(item);
            }
        }

        internal static string[] ReadArray(this BinaryReader reader,string[] prefixes = null)
        {
            int count = reader.ReadInt32();
            string[] result = new string[count];
            for (int index = 0; index < count; index++)
            {
                if (prefixes != null)
                {
                    int prefixIndex = reader.ReadInt32();
                    result[index] = reader.ReadString();
                    if (prefixIndex != -1)
                    {
                        result[index] =
                            DHUtility.Format("{0}{1}", prefixes[prefixIndex], result[index]);
                    }
                }
                else
                {
                    result[index] = reader.ReadString();
                }
            }

            return result;
        }
        
        internal static void WriteArray(this BinaryWriter writer,IEnumerable<Type> data)
        {
            writer.Write(data.Count());
            foreach (var item in data)
            {
                writer.Write(item.Assembly.FullName);
                writer.Write(item.FullName);
            }
        }

        internal static Type CreateType(string assemblyName, string className)
        {
            if (string.IsNullOrEmpty(assemblyName) || string.IsNullOrEmpty(className))
                return null;

            var assembly = Assembly.Load(assemblyName);
            if (assembly != null)
                return assembly.GetType(className);

            return null;
        }
        
        internal static Type[] ReadTypeArray(this BinaryReader reader)
        {
            int count = reader.ReadInt32();
            Type[] types = new Type[count];
            for (int index = 0; index < count; index++)
            {
                var assemblyName = reader.ReadString();
                var className = reader.ReadString();
                types[index] = CreateType(assemblyName, className);
            }

            return types;
        }
        
        /// <summary>
        /// Deserializes an object from an array at a specified index.  Supported types are ASCIIString, UnicodeString, UInt16, UInt32, Int32, Hash128, JsonObject
        /// </summary>
        /// <param name="reader">The binary stream reader to read data</param>
        /// <returns>The deserialized object.</returns>
        internal static object ReadObjectFromByteArray(this BinaryReader reader)
        {
            try
            {
                ObjectType keyType = (ObjectType)reader.ReadByte();
                switch (keyType)
                {
                    case ObjectType.String:
                    {
                        return reader.ReadString();
                    }
                    case ObjectType.UInt16: return reader.ReadUInt16();
                    case ObjectType.UInt32: return reader.ReadUInt32();
                    case ObjectType.Int32: return reader.ReadInt32();
                    case ObjectType.Hash128: return Hash128.Parse(reader.ReadString());
                    case ObjectType.Type: return Type.GetTypeFromCLSID(new Guid(reader.ReadString()));
                    case ObjectType.JsonObject:
                    {
                        string assemblyName = reader.ReadString();
                        string className = reader.ReadString();
                        string jsonText = reader.ReadString();
                        var assembly = Assembly.Load(assemblyName);
                        var t = assembly.GetType(className);
                        return JsonUtility.FromJson(jsonText, t);
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.LogException(ex);
            }
            return null;
        }

        /// <summary>
        /// Write an object to a byte array
        /// </summary>
        /// <param name="obj">The object to write.</param>
        /// <param name="writer">The stream writer to write object</param>
        /// <returns>The number of bytes written.</returns>
        internal static void WriteObjectToByteList(this BinaryWriter writer,object obj)
        {
            var objectType = obj.GetType();
            if (objectType == typeof(string))
            {
                string str = obj as string;
                if (str == null)
                    str = string.Empty;
                writer.Write((byte)ObjectType.String);
                writer.Write(str);
                return;
            }

            if (objectType == typeof(UInt32))
            {
                writer.Write((byte)ObjectType.UInt32);
                writer.Write((UInt32)obj);
                return;
            }

            if (objectType == typeof(UInt16))
            {
                writer.Write((byte)ObjectType.UInt16);
                writer.Write((UInt16)obj);
                return;
            }

            if (objectType == typeof(Int32))
            {
                writer.Write((byte)ObjectType.Int32);
                writer.Write((Int32)obj);
                return;
            }

            if (objectType == typeof(int))
            {
                writer.Write((byte)ObjectType.Int32);
                writer.Write((Int32)obj);
                return;
            }

            if (objectType == typeof(Hash128))
            {
                var guid = (Hash128)obj;
                writer.Write((byte)ObjectType.Hash128);
                writer.Write(guid.ToString());
                return;
            }

            if (objectType == typeof(Type))
            {
                writer.Write((byte)ObjectType.Type);
                writer.Write(objectType.GUID.ToString());
                return;
            }

            var attrs = objectType.GetCustomAttributes(typeof(SerializableAttribute), true);
            if (attrs.Length == 0)
            {
                writer.Write((byte)0);
                return;
            }

            writer.Write((byte) 1);
            writer.Write((byte) ObjectType.JsonObject);
            //write assembly name
            writer.Write(objectType.Assembly.FullName);
            //write class name
            var objName = objectType.FullName;
            if (objName == null)
                objName = string.Empty;
            writer.Write(objName);
            //write json data
            writer.Write(JsonUtility.ToJson(obj));
        }
    }
}