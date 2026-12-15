using System;
using System.Collections.Generic;
using Google.Protobuf;
using Qd.Proto;
using BattleData;

namespace BGame.Battle
{   
    //序列化成json 文件 存到本地作为测试用例
    //public struct LocalMsgData 
    //{
    //    public int lastHash;
    //    public List<RspNotifyBattlePush> msgCommands;
    //}

    //public struct LocalTempMsgData //由于含有byte结构 直接按RspNotifyBattlePush解析会报错 二次处理一下
    //{
    //    public int lastHash;
    //    public List<TempBattlePush> msgCommands;
    //}

    //public struct TempBattlePush //由于含有byte结构 直接按RspNotifyBattlePush解析会报错 二次处理一下
    //{
    //   public int CTY; //CommandType
    //   public byte[] CMD; //BattleCommand
    //   public int IDX;//frameIndex
    //}

    public struct LocalMsgData 
    {
        public JInt lastHash;
        public List<RspNotifyBattlePush> msgCommands;
    }

    public struct LocalTempMsgData //由于含有byte结构 直接按RspNotifyBattlePush解析会报错 二次处理一下
    {
        public JInt lastHash;
        public List<TempBattlePush> msgCommands;
    }

    public struct TempBattlePush //由于含有byte结构 直接按RspNotifyBattlePush解析会报错 二次处理一下
    {
       public JInt CTY; //CommandType
       public byte[] CMD; //BattleCommand
       public JInt IDX;//frameIndex
    }

    //public class TestUnit 
    //{
    //  public CarSimpleItem car;
    //  public List<HeroSimpleItem> heros;
    //  public List<TempBattlePush> msgCommands;
    //}
}