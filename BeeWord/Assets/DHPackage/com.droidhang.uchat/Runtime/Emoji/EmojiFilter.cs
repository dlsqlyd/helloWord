using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using TMPro;
using UnityEngine;

namespace DH.UChat
{
    public class FilterRangeInfo
    {
        public byte[] BeginCode = new byte[4];
        public byte[] EndCode = new byte[4];
    }
    
    public static class EmojiFilter
    {
        public static bool HasInit = false;
        
        private static byte[] uCodes = null;
        private static readonly List<byte[]> emojiUnicodeList = new List<byte[]>();
        private static int defaultByteCount = 1;
        public static List<FilterRangeInfo> FilterList;
        private static char[] tmpCharArray = new char[2];

        private static byte[] TmpCodeArray
        {
            get
            {
                if (uCodes == null)
                {
                    var bigUTF32Encoding = Encoding.GetEncoding(12001);
                    var maxCount = bigUTF32Encoding.GetMaxByteCount(defaultByteCount);
                    uCodes = new byte[maxCount];
                }

                return uCodes;
            }
        }

        public static void InitEmojiArray(string emojiString, List<byte> filterRangeArray)
        {
            if (HasInit)
            {
                return;
            }

            HasInit = true;

            FilterList = new List<FilterRangeInfo>();
            for (int i = 0; i < filterRangeArray.Count; i += 8)
            {
                if (i + 8 <= filterRangeArray.Count)
                {
                    FilterRangeInfo rangeInfo = new FilterRangeInfo();
                    for (int k = 0; k < 4; ++k)
                    {
                        rangeInfo.BeginCode[k] = filterRangeArray[i + k];
                        rangeInfo.EndCode[k] = filterRangeArray[i + k + 4];
                    }

                    FilterList.Add(rangeInfo);
                }
            }
            
            emojiUnicodeList.Clear();

            if (!string.IsNullOrEmpty(emojiString))
            {
                TextElementEnumerator charEnum = StringInfo.GetTextElementEnumerator(emojiString);

                while (charEnum.MoveNext())
                {
                    string curCharStr = charEnum.GetTextElement();
                    var bigUTF32Encoding = Encoding.GetEncoding(12001);
                    var len = bigUTF32Encoding.GetBytes(curCharStr, 0, curCharStr.Length,
                        TmpCodeArray, 0);
                    var emojiCode = new byte[len];

                    Array.Copy(TmpCodeArray, emojiCode, len);
                    emojiUnicodeList.Add(emojiCode);
                }
            }
        }

        private static bool IsValidEmoji(byte[] codeArray, int len)
        {
            bool valid = false;

            foreach (var curEmojiCode in emojiUnicodeList)
            {
                if (curEmojiCode.Length == len)
                {
                    var same = true;
                    
                    for (int i = 0; i < len; ++i)
                    {
                        if (codeArray[i] != curEmojiCode[i])
                        {
                            same = false;
                            break;
                        }
                    }

                    if (!same) continue;
                    
                    valid = true;
                    break;
                }
            }

            return valid;
        }

        private static char ReturnChar(char ch, int len)
        {
#if UNITY_EDITOR
            //Debug.LogWarning(ShowHexValues(TmpCodeArray, len));
#endif
            return ch;
        }
        
        private static string ShowHexValues(byte[] codes, int len)
        {
            string hexString = "";
            for (int i = 0; i < len; ++i)
            {
                var ch = codes[i];
                hexString += $"{ch:X2} ";
            }

            return hexString;
        }

        public static char Validate(ref string text, ref int pos, char ch)
        {
            if (Char.IsHighSurrogate(ch)) //代理对的高位不要过滤
            {
                return ReturnChar(ch, 0);
            }
            
            int charLen = 1;

            if (pos > 0 && Char.IsLowSurrogate(ch))
            {
                tmpCharArray[0] = text[pos - 1];
                tmpCharArray[1] = ch;
                charLen = 2;
            }
            else
            {
                tmpCharArray[0] = ch;
            }

            var bigUTF32Encoding = Encoding.GetEncoding(12001);
            var len = bigUTF32Encoding.GetBytes(tmpCharArray, 0, charLen, TmpCodeArray, 0);
            
            // Emoji表情对应的Unicode编码点为
            // U+00 01 F1 00 – 00 01 F6 FF
            // U+00 01 F9 00 – 00 01 FA FF
            //是emoji表情
            if (IsValidEmoji(TmpCodeArray, len))
            {
                return ReturnChar(ch, len);
            }
            
            //iOS平台不过滤\u2006
#if UNITY_IOS || UNITY_IPHONE
            if (TmpCodeArray[0] == 0x00 && TmpCodeArray[1] == 0x00 && TmpCodeArray[2] == 0x20 && TmpCodeArray[3] == 0x06)
            {
                return ReturnChar(ch, len);
            }
#endif
            
            //U+00 00 20 00 - U+00 00 20 6F 是一些特殊字符
            //U+00 00 20 D0 - U+00 00 20 FF 是一些特殊字符
            //U+00 00 29 00 - U+00 00 29 7F 是一些特殊字符
            //U+00 00 FE 00 - U+00 00 FE 0F 是一些特殊字符
            //U+00 00 FF F0 - U+00 00 FF FF 是一些特殊字符
            //U+00 00 26 00 - U+00 00 26 FF
            //U+00 0E 00 00 - U+00 OE 00 7F 是一些特殊字符

            bool needFilter = false;

            if (FilterList != null)
            {
                foreach (var filterInfo in FilterList)
                {
                    if (filterInfo.BeginCode == null || filterInfo.EndCode == null)
                    {
                        continue;
                    }
                    
                    if (len != filterInfo.BeginCode.Length || len != filterInfo.EndCode.Length)
                    {
                        continue;
                    }
                    
                    bool inRange = true;
                            
                    for (int i = 0; i < len; ++i)
                    {
                        if (TmpCodeArray[i] < filterInfo.BeginCode[i] || TmpCodeArray[i] > filterInfo.EndCode[i])
                        {
                            inRange = false;
                            break;
                        }
                    }

                    if (inRange)
                    {
                        needFilter = true;
                        break;
                    }
                }
            }

            if (!needFilter)
            {
                return ReturnChar(ch, len);
            }

            if (charLen == 2)
            {
                text = text.Remove(pos - 1, 1);
                pos -= 1;
            }
            
            return (char)0;
        }
    }
}