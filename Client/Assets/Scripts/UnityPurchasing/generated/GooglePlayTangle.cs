// WARNING: Do not modify! Generated file.

namespace UnityEngine.Purchasing.Security {
    public class GooglePlayTangle
    {
        private static byte[] data = System.Convert.FromBase64String("JzzNzd19hITXLF4EDVNxEACHKrUmlBc0JhsQHzyQXpDhGxcXFxMWFcAor/Tb1K/BymOJPzr6FQ6ntdEWg+TGx/OymnXQaWbBUapQfOhq/E6Df6PieoJjTQeEG1IacVq9fPglIQfgW1tPgHLSpbKTJlm6eEegBw7i+DZHNACXLyQh0f3jTNKtE4NtVLkHUNe/jEQmaq85A/3nKT+Y7iGTTpQXGRYmlBccFJQXFxb6DxqwHq224/FQ4FDonaPPQ30gNcShnCW+dge9Hbzm/Cc1i9Gm0Hz1qbJsqmX5CBjQX5cdGyM/Gge1NoXxC5XJ5ae4Y6kmwgZ6nUCGdh/sRG6p3d2TaDkahkXtAt4JPjtYpX4jtG0uKXeQFw3uMqmIaqVT4RQVFxYX");
        private static int[] order = new int[] { 4,4,8,9,5,13,12,12,13,11,11,11,12,13,14 };
        private static int key = 22;

        public static readonly bool IsPopulated = true;

        public static byte[] Data() {
        	if (IsPopulated == false)
        		return null;
            return Obfuscator.DeObfuscate(data, order, key);
        }
    }
}
