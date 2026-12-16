public static class TelemetryBuffer
{
    public static byte[] ToBuffer(long reading)
    {
        List<byte> result = new List<byte>();
        byte firstByte = 0;
        switch (reading)
        {
            case >= 4294967296 :
                firstByte = 248;
                result = BitConverter.GetBytes((long) reading).ToList();
                break;
            case >= 2147483648 :
                firstByte = 4;
                result = BitConverter.GetBytes((uint) reading).ToList();
                break;
            case >= 65536 :
                firstByte = 252;
                result = BitConverter.GetBytes((int) reading).ToList();
                break;
            case >= 0 :
                firstByte = 2;
                result = BitConverter.GetBytes((ushort) reading).ToList();
                break;
            case >= -32768 :
                firstByte = 254;
                result = BitConverter.GetBytes((short) reading).ToList();
                break;
            case >= -2147483648 :
                firstByte = 252;
                result = BitConverter.GetBytes((int) reading).ToList();
                break;
            case >= long.MinValue :
                firstByte = 248;
                result = BitConverter.GetBytes((long) reading).ToList();
                break;
                
        }
        result.Insert(0, firstByte);
        while (result.Count() < 9)
        {
            result.Add(0);
        }
        return result.ToArray();
    }

    public static long FromBuffer(byte[] buffer)
    {
        byte first = buffer[0];
        byte[] numberArray = buffer;
        long result = 0;
        switch(first)
        {
            case 254 :
                //short
                result = BitConverter.ToInt16(numberArray, 1);
                break;
            case 252 :
                //int
                result = BitConverter.ToInt32(numberArray, 1);
                break;
            case 248 :
                //long
                result = BitConverter.ToInt64(numberArray, 1);
                break;
            case 4 :
                //uint
                result = BitConverter.ToUInt32(numberArray, 1);
                break;
            case 2 :
                //ushort
                result = BitConverter.ToUInt16(numberArray, 1);
                break;
        }
        return result;
    }
}
