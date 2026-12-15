using System;
using System.Diagnostics;

namespace DH.Log
{
    public class Benchmark : IDisposable
    {
        private Stopwatch sw;
        private string tag;
        
        public Benchmark(string tag)
        {
            this.tag = tag;
            sw = Stopwatch.StartNew();
        }
        
        public void Dispose()
        {
            sw.Stop();
            ULogClient.Debug($"{tag} elapsed {sw.ElapsedMilliseconds} ms");
        }
    }
}