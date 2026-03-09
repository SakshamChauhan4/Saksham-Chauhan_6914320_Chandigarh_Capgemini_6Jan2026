using System;

namespace leap{
  class Logic{
    public int palindrome(int input1){
      if(input1<0){
        return -1;
      }
      int original = input1;
      int reverse = 0;
      while(input1>0){
        int digit = input1%10;
        input1 /= 10;
        reverse = (reverse*10)+digit;
      }
      if(original==reverse){
        return 1;
      }
      else{
        return -2;
      }
    }
  }
  class Solution{
    static void Main(String[] args){
      int input1 = 13231;
      Logic a = new Logic();
      int output1 = a.palindrome(input1);
      Console.Write(output1);
    }
  }
}
