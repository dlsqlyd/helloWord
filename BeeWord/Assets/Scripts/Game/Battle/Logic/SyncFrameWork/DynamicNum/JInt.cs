namespace BGame.Battle
{
    public struct JInt
    {
        internal int ObscuredInt;
        internal int ObscuredKey;
        internal int OriginalValue;

        private int Value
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
                    ObscuredKey = JRandom.RandomNum(int.MaxValue - value);
                    ObscuredInt = value + ObscuredKey;
                }
            }
        }

        public JInt(int val = 0)
        {
            ObscuredInt = 0;
            ObscuredKey = 0;
            OriginalValue = 0;
            Value = val;
        }

        public static implicit operator JInt(int val) => new JInt(val);
        public static implicit operator int(JInt val) => val.Value;
        public static bool operator ==(JInt a, JInt b) => a.Value == b.Value;
        public static bool operator ==(JInt a, int b) => a.Value == b;

        public static bool operator !=(JInt a, JInt b) => a.Value != b.Value;
        public static bool operator !=(JInt a, int b) => a.Value != b;

        public static JInt operator ++(JInt a)
        {
            a.Value++;
            return a;
        }

        public static JInt operator --(JInt a)
        {
            a.Value--;
            return a;
        }

        public static JInt operator +(JInt a, JInt b) => new JInt(a.Value + b.Value);
        public static JInt operator +(JInt a, int b) => new JInt(a.Value + b);

        public static JInt operator -(JInt a, JInt b) => new JInt(a.Value - b.Value);
        public static JInt operator -(JInt a, int b) => new JInt(a.Value - b);

        public static JInt operator *(JInt a, JInt b) => new JInt(a.Value * b.Value);
        public static JInt operator *(JInt a, int b) => new JInt(a.Value * b);

        public static JInt operator /(JInt a, JInt b) => new JInt(a.Value / b.Value);
        public static JInt operator /(JInt a, int b) => new JInt(a.Value / b);

        public static JInt operator %(JInt a, JInt b) => new JInt(a.Value % b.Value);
        public static JInt operator %(JInt a, int b) => new JInt(a.Value % b);

        public override string ToString() => Value.ToString();
        public override int GetHashCode() => Value.GetHashCode();

        public override bool Equals(object obj) => Value.Equals(obj is JInt ? ((JInt)obj).Value : obj);
        
        public void Log()
        {
            var result = ObscuredInt - ObscuredKey;
            // Console.WriteLine($"偏移值: {ObscuredKey}, 加密数值: {ObscuredInt}, 内存中钓鱼的数值: {OriginalValue}，实际数值：{result}");
        }
    }
}