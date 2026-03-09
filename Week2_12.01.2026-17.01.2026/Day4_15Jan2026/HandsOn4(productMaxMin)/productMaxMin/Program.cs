using System;

namespace Product{
  class Logic{
    public static int Mul(int[] input1, int input2){
      if(input2<0){
        return -2;
      }
      for(int i = 0; i<input2; i++){
        if(input1[i]<0){
          return -1;
        }
      }
      Array.Sort(input1);
      int product = input1[0] * input1[input2 - 1];
      return product;
    }
  }
  class Solution{
    static void Main(String[] args){
      int[] input1 = {7,5,2,6,8,4};
      int input2 = 6;

      int output1 = Logic.Mul(input1, input2);
      Console.Write(output1);
    }
  }
}
