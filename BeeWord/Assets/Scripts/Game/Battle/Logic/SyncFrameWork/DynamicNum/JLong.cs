namespace BGame.Battle
{
    public struct JLong
    {
        internal long ObscuredInt;
        internal long ObscuredKey;
        internal long OriginalValue;

        private long Value
        {
            get
            {
                var result = ObscuredInt - ObscuredKey;
                if (!OriginalValue.Equals(result))
                {
                    // AntiCheatHelper.OnDetected();
                }
                return result;
            }

            set
            {
                OriginalValue = value;
                unchecked
                {
                    ObscuredKey = JRandom.RandomNum(int.MaxValue - (int)value);
                    ObscuredInt = value + ObscuredKey;
                }
                // Log();
            }
        }

        public JLong(long val = 0)
        {
            ObscuredInt = 0;
            ObscuredKey = 0;
            OriginalValue = 0;
            Value = val;
        }

        public static implicit operator JLong(long val) => new JLong(val);
        public static implicit operator JLong(JInt val) => new JLong(val);
        public static implicit operator JLong(int val) => new JLong(val);
        public static implicit operator long(JLong val) => val.Value;
        public static bool operator ==(JLong a, JLong b) => a.Value == b.Value;
        public static bool operator ==(JLong a, long b) => a.Value == b;
        public static bool operator ==(JLong a, int b) => a.Value == b;

        public static bool operator !=(JLong a, JLong b) => a.Value != b.Value;
        public static bool operator !=(JLong a, long b) => a.Value != b;
        public static bool operator !=(JLong a, int b) => a.Value != b;

        public static JLong operator ++(JLong a)
        {
            a.Value++;
            return a;
        }
      

        public static JLong operator --(JLong a)
        {
            a.Value--;
            return a;
        }

        public static JLong operator +(JLong a, JLong b) => new JLong(a.Value + b.Value);
        public static JLong operator +(JLong a, long b) => new JLong(a.Value + b);
        public static JLong operator +(JLong a, int b) => new JLong(a.Value + b);

        public static JLong operator -(JLong a, JLong b) => new JLong(a.Value - b.Value);
        public static JLong operator -(JLong a, long b) => new JLong(a.Value - b);
        public static JLong operator -(JLong a, int b) => new JLong(a.Value - b);

        public static JLong operator *(JLong a, JLong b) => new JLong(a.Value * b.Value);
        public static JLong operator *(JLong a, long b) => new JLong(a.Value * b);
        public static JLong operator *(JLong a, int b) => new JLong(a.Value * b);

        public static JLong operator /(JLong a, JLong b) => new JLong(a.Value / b.Value);
        public static JLong operator /(JLong a, long b) => new JLong(a.Value / b);
        public static JLong operator /(JLong a, int b) => new JLong(a.Value / b);

        public static JLong operator %(JLong a, JLong b) => new JLong(a.Value % b.Value);
        public static JLong operator %(JLong a, long b) => new JLong(a.Value % b);
        public static JLong operator %(JLong a, int b) => new JLong(a.Value % b);

        public override string ToString() => Value.ToString();
        public override int GetHashCode() => Value.GetHashCode();

        public override bool Equals(object obj) => Value.Equals(obj is JLong ? ((JLong)obj).Value : obj);
        
        public void Log()
        {
            var result = ObscuredInt - ObscuredKey;
            UnityEngine.Debug.Log($"偏移值: {ObscuredKey}, 加密数值: {ObscuredInt}, 内存中钓鱼的数值: {OriginalValue}，实际数值：{result}");
        }
    }
}