using System;
namespace biToDec
{
  class ConversionProcess
  {
    public static int ConvertBinary(int input1)
    {
      int num = input1;
      int decimalValue = 0;
      int baseValue = 1;
      int digitCount = 0;

      while (num > 0)
      {
        int digit = num % 10;
        if (digit != 0 && digit != 1)
          return -1;

        decimalValue += digit * baseValue;
        baseValue *= 2;

        digitCount++;
        num /= 10;
      }
      if (digitCount > 5)
        return -2;
      return decimalValue;
    }
  }
  class Program
  {
    public static void Main(String[] args)
    {
      Console.WriteLine(ConversionProcess.ConvertBinary(1000));
    }
  }
}
