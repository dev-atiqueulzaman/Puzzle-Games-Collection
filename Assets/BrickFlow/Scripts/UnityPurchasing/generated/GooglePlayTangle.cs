// WARNING: Do not modify! Generated file.

namespace UnityEngine.Purchasing.Security {
    public class GooglePlayTangle
    {
        private static byte[] data = System.Convert.FromBase64String("Mz9kY9JdglR6m1r8W4AiTleFIce/Y5SS33Q2xFGycrnjiUH1f7pqe5PvVh2GdOYL8bxoYVCwjDByYASXe3ktBwtaxzBAwFuEPIXGoA+ydxQoi7ODT4/Fi7oL+BHtHC2Bq2YuoK36r9EoMJtQjgHggxHLe7+TD3bRBbc0FwU4Mzwfs32zwjg0NDQwNTb5Pm8cIaMxOjeHsD2m+psERD6pG7c0OjUFtzQ/N7c0NDX1f+AKgrcDAfcO2IU4u4roH/ONyGnnyXZB9U01kFngCFqsLmuF3aZ0WDTuJ376pD3gDznpdLTv2T7aP+x1MMoZwLfpZZkHeaamm1ylIfeZkI9nVXiRCX7SzRn0LZBcQqEzg97BJjQctUTXwzT+b00fQGqU0jc2NDU0");
        private static int[] order = new int[] { 12,11,7,7,5,5,12,10,11,9,12,11,13,13,14 };
        private static int key = 53;

        public static readonly bool IsPopulated = true;

        public static byte[] Data() {
        	if (IsPopulated == false)
        		return null;
            return Obfuscator.DeObfuscate(data, order, key);
        }
    }
}
