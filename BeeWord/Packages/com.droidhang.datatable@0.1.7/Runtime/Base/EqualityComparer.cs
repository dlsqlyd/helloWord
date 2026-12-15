using System;
using System.Collections.Generic;
using System.Linq.Expressions;

namespace DH.Config
{
    public class LongComparer : IEqualityComparer<long>
    {
        /// <summary>
        /// The singleton accessor.
        /// </summary>
        public static readonly LongComparer Default = new LongComparer();
            
        public bool Equals(long x, long y)
        {
            return x == y;
        }

        public int GetHashCode(long obj)
        {
            return obj.GetHashCode();
        }
    }
    
    public class IntComparer : IEqualityComparer<int>
    {
        /// <summary>
        /// The singleton accessor.
        /// </summary>
        public static readonly IntComparer Default = new IntComparer();
            
        public bool Equals(int x, int y)
        {
            return x == y;
        }

        public int GetHashCode(int obj)
        {
            return obj.GetHashCode();
        }
    }
    
    public class StringComparer : IEqualityComparer<string>
    {
        /// <summary>
        /// The singleton accessor.
        /// </summary>
        public static readonly StringComparer Default = new StringComparer();
        
        public bool Equals(string x, string y)
        {
            return x == y;
        }

        public int GetHashCode(string obj)
        {
            return obj.GetHashCode();
        }
    }

    /// <summary>
    /// https://www.codeproject.com/Articles/33528/Accelerating-Enum-Based-Dictionaries-with-Generic#xx2933324xx
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public class EnumComparer<T> : IEqualityComparer<T> where T : struct, IComparable, IConvertible, IFormattable
    {
        private static readonly Func<T, T, bool> EqualsFunc;
        private static readonly Func<T, int> GetHashCodeFunc;
        
        /// <summary>
        /// The singleton accessor.
        /// </summary>
        public static readonly EnumComparer<T> Default;
        /// <summary>
        /// Initializes the <see cref="EnumComparer{TEnum}"/> class
        /// by generating the GetHashCode and Equals methods.
        /// </summary>
        static EnumComparer()
        {
            GetHashCodeFunc = GenerateGetHashCode();
            EqualsFunc = GenerateEquals();
            Default = new EnumComparer<T>();
        }
        
        private static Func<T, T, bool> GenerateEquals()
        {
            var xParam = Expression.Parameter(typeof(T), "x");
            var yParam = Expression.Parameter(typeof(T), "y");
            var equalExpression = Expression.Equal(xParam, yParam);
            return Expression.Lambda<Func<T, T, bool>>(equalExpression, new[] 
                { xParam, yParam }).Compile();
        }
        private static Func<T, int> GenerateGetHashCode()
        {
            var objParam = Expression.Parameter(typeof(T), "obj");
            var underlyingType = Enum.GetUnderlyingType(typeof (T));
            var convertExpression = Expression.Convert(objParam, underlyingType);
            var getHashCodeMethod = underlyingType.GetMethod("GetHashCode");
            var getHashCodeExpression = Expression.Call(convertExpression, getHashCodeMethod);
            return Expression.Lambda<Func<T, int>>(getHashCodeExpression, new[] 
                { objParam }).Compile();
        }

        public bool Equals(T x, T y)
        {
            return EqualsFunc.Invoke(x, y);
        }

        public int GetHashCode(T obj)
        {
            return GetHashCodeFunc.Invoke(obj);
        }
    }
}