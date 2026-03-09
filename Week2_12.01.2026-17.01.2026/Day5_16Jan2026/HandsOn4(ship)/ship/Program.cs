using System;

namespace ship{
  class Logic{
    public int[] shipProb(int[] input1, int[] input2, int input3){
      if(input3<0){
        return new int[] { -2 };
      }
      for(int i = 0; i<input3; i++){
        if(input1[i] == 0 || input2[i]==0){
          return new int[] { -1 };
        }
      }
      int[] sum = new int[input3];
      for(int i = 0; i<input3; i++){
        sum[i] = input1[i] + input2[input3-i-1];
      }
      return sum;
    }
  }
  class Solution{
    static void Main(String[] args){
      int[] input1 = { 1, 2, 3, 4 };
      int[] input2 = { 4, 3, 2, 1 };
      int input3 = 4;
      Logic a = new Logic();
      int[] output1 = a.shipProb(input1,input2,input3);
      foreach(int val in output1){
        Console.Write(val + " ");
      }
    }
  }
}
