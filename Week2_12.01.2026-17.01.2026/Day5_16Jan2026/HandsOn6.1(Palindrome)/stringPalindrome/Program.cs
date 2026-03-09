using System;

namespace stringPalindrome
{
  class Logic
  {
    public int StringCheck(string input)
    {
      // null check FIRST
      if (input == null)
        return 0;

      int left = 0;
      int right = input.Length - 1;
      int isPalindrome = 1;   

      while (left < right)
      {
        if (input[left] != input[right])
        {
          isPalindrome = 0;
          break;
        }
        left++;
        right--;
      }

      return isPalindrome;
    }
  }

  class Program
  {
    static void Main(string[] args)
    {
      string input = "racecar";   // MUST be string

      Logic obj = new Logic();
      int result = obj.StringCheck(input);

      Console.WriteLine(result);  // 1 = palindrome, 0 = not
    }
  }
}
