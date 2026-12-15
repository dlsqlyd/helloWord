using System.IO;
using DHFramework;
using UnityEngine;

namespace DH.Asset.Editor
{
    public class LuaCompiler
    {
        private string command;
        private IEncryptor encryptor;

        public LuaCompiler(string command) : this(command, null)
        {
        }

        public LuaCompiler(string command, IEncryptor encryptor)
        {
            this.command = command;
            this.encryptor = encryptor;
        }

        public void Compile(string inputFilename, string outputFilename, bool debug)
        {
            Compile(new FileInfo(inputFilename), new FileInfo(outputFilename), debug);
        }

        public void Compile(FileInfo inputFile, FileInfo outputFile, bool debug)
        {
            if (!inputFile.Exists)
            {
                UnityEngine.Debug.LogErrorFormat("Not found the file \"{0}\"", inputFile.FullName);
                return;
            }

            if (!outputFile.Directory.Exists)
                outputFile.Directory.Create();

            var outputFilePath = outputFile.FullName.Contains("Package") ? outputFile.FullName : $"Assets{outputFile.FullName.Substring(Application.dataPath.Length)}";
            var inputFilePath = inputFile.FullName.Contains("Package") ? inputFile.FullName : $"Assets{inputFile.FullName.Substring(Application.dataPath.Length)}";
            
            RunCMD(command, string.Format(" {0} -o \"{1}\" \"{2}\"", debug ? "" : "-s", outputFilePath, inputFilePath));

            if (this.encryptor != null && outputFile.Exists)
            {
                byte[] buffer = File.ReadAllBytes(outputFile.FullName);
                File.WriteAllBytes(outputFile.FullName, encryptor.Encrypt(buffer));
            }
        }

        public void Copy(FileInfo inputFile, FileInfo outputFile)
        {
            if (!inputFile.Exists)
            {
                UnityEngine.Debug.LogErrorFormat("Not found the file \"{0}\"", inputFile.FullName);
                return;
            }

            if (!outputFile.Directory.Exists)
                outputFile.Directory.Create();

            byte[] buffer = File.ReadAllBytes(inputFile.FullName);
            if (encryptor != null)
                buffer = encryptor.Encrypt(buffer);

            File.WriteAllBytes(outputFile.FullName, buffer);
        }

        public static void RunCMD(string command, string args)
        {
            var result = CommandUtil.RunNormalCommand(command, args, null,false);

            if (result.exitCode != 0)
            {
                Debug.LogError(result.message);
            }
        }
    }
}