using System;
using System.Diagnostics;

namespace DH.UNet
{
    public sealed class UNetException : Exception
    {
        public UNetException() : base()
        {
        }

        public UNetException(string message) : base(message)
        {
        }

        public UNetException(string message, Exception inner) : base(message, inner)
        {
        }
        
        [Conditional("DEBUG")]
        public static void Assert(bool isOk, string message)
        {
            if (!isOk)
                throw new UNetException(message);
        }
        
        [Conditional("DEBUG")]
        public static void Assert(bool isOk)
        {
            if (!isOk)
                throw new UNetException();
        }
    }
}