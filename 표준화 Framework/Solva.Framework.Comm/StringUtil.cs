using System;
using System.Linq;
using System.Text;
using System.Security.Cryptography;

namespace Solva.Framework.Comm
{
    public class StringUtil
    {
        public static String charRightFill(String original, String fillStr, int len)
        {
            String resultSTR = "";
            for (int i = 0; i < len; i++)
            {
                resultSTR += fillStr;
            }

            return original + resultSTR;
        }

        public static String charLeftFill(String original, String fillStr, int len)
        {
            String fillSTR = "";
            for (int i = 0; i < len; i++)
            {
                fillSTR += fillStr;
            }

            return fillSTR + original;
        }

        public static String nullString(String orgStr)
        {
            return nullString(orgStr, "");
        }

        public static String nullString(String orgStr, String newStr)
        {
            if (orgStr == null) orgStr = newStr;
            else if (orgStr.Equals("")) orgStr = EmptyString(orgStr, newStr);
            else if (orgStr.Equals("<NULL>")) orgStr = newStr;

            return orgStr;
        }

        public static String EmptyString(String orgStr, String newStr)
        {
            if (orgStr.Equals("")) orgStr = newStr;

            return orgStr;
        }

        public static String RemoveLeftString(String original, String removeChar)
        {
            for (int i = 0; i < original.Length; i++)
            {
                if (original.StartsWith(removeChar))
                {
                    original = original.Substring(1);
                }
                else
                {
                    break;
                }
            }

            return original;
        }

        public static String RemoveRightString(String original, String removeChar)
        {
            for (int i = 0; i < original.Length; i++)
            {
                if (original.EndsWith(removeChar))
                {
                    original = original.Substring(0, original.Length - 1);
                }
                else
                {
                    break;
                }
            }

            return original;
        }

        public static byte[] ByteAppend(byte[] first, byte[] second)
        {
            byte[] resultData = new byte[first.Length + second.Length];

            Array.Copy(first, 0, resultData, 0, first.Length);
            Array.Copy(second, 0, resultData, first.Length, second.Length);

            return resultData;
        }

        public static byte[] ByteAppend(byte[] frist, byte second)
        {
            byte[] resultData = new byte[frist.Length + 1];

            Array.Copy(frist, 0, resultData, 0, frist.Length);
            resultData[resultData.Length - 1] = second;

            return resultData;
        }

        public static String[] StringSplit(String org, int split, int len)
        {
            String[] resultSTR = new String[len];

            int startIndex = 0;
            for (int i = 0; i < len; i++)
            {
                resultSTR[i] = org.Substring(startIndex, split);
                startIndex += split;
            }
            return resultSTR;
        }

        public static byte[] StringToByteArray(String hex)
        {
            return Enumerable.Range(0, hex.Length)
                     .Where(x => x % 2 == 0)
                     .Select(x => Convert.ToByte(hex.Substring(x, 2), 16))
                     .ToArray();

        }

        public static String HexToString(byte[] hex)
        {
            String tmp = "";
            if (hex != null && hex.Length > 0)
            {
                tmp = BitConverter.ToString(hex);
                return tmp;
            }
            return tmp;
        }

        public static String HexToStringR(byte[] hex)
        {
            String tmp = "";
            if (hex != null && hex.Length > 0)
            {
                tmp = BitConverter.ToString(hex).Replace("-", "");
                return tmp;
            }
            return tmp;
        }

        public static String[] HexToStringArray(byte[] hex)
        {
            //Logger.log.Debug("==> hex : " + BitConverter.ToString(hex));
            String[] tmp = BitConverter.ToString(hex).Split('-');
            return tmp;
        }

        public static int HexToInt32(byte[] hex)
        {
            Int32 tmpINT = (Int32)Convert.ToUInt32(HexToStringR(hex), 16);
            return tmpINT;
        }

        public static String SHA256(String value)
        {
            SHA256Managed sha256 = new SHA256Managed();
            byte[] tmp = sha256.ComputeHash(Encoding.UTF8.GetBytes(value));
            return Base64String(tmp);
        }

        public static String Base64String(byte[] tmp)
        {
            return Convert.ToBase64String(tmp);
        }

        public static bool IsAvailableIP(String ip)
        {
            if (ip == null) return false;
            if (ip.Length > 15 || ip.Length < 7) return false;

            int nNumCount = 0;
            int nDotCount = 0;
            for (int i = 0; i < ip.Length; i++)
            {
                if (ip[i] < '0' || ip[i] > '9')
                {
                    if ('.' == ip[i])
                    {
                        ++nDotCount;
                        nNumCount = 0;
                    }
                    else
                        return false;
                }
                else
                {
                    if (++nNumCount > 3) return false;
                }
            }
            if (nDotCount != 3) return false;

            return true;
        }
    }
}