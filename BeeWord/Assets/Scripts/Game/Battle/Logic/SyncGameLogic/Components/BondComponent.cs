namespace BGame.Battle
{
    public class BondComponent : ComponentBase
    {
        //key: BondType羁绊类型, value: BondData(buffId + 累计值)
        public MapList<int, BondData> BondDatas = new MapList<int, BondData>();

        public override void Clear()
        {
            IsExecutable = true;
            var keys = BondDatas.Keys;
            for (int i = 0; i < keys.Count; i++)
            {
                BondDatas[keys[i]].Clear();
            }
            BondDatas.Clear();
        }

        #region 序列化与反序列化
        public override byte[] Serialize(bool isLog, ref string logstr)
        {
            using (ByteBuffer buffer = new ByteBuffer())
            {
                byte[] bytesStr = buffer.WriteBool(IsExecutable)
                    .WriteMap<int, BondData>(BondDatas,
                        (key) => { buffer.WriteInt32(key); },
                        (bondData) => { bondData.Serialize(buffer); })
                    .Getbuffer();
                return bytesStr;
            }
        }

        public override void Deserialize(byte[] bytes)
        {
            using (ByteBuffer buffer = new ByteBuffer(bytes))
            {
                this.IsExecutable = buffer.ReadBool();
                this.BondDatas = buffer.ReadMap<int, BondData>(
                    () => buffer.ReadInt32(),
                    () => new BondData().Deserialize(buffer));
            }
        }
        #endregion
    }
}
