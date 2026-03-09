using System;
using System.Collections.Generic;

namespace sortAndInsert{
  class Logic{
    public static int[] op(int[] input1, int input2, int input3){
      if(input2<0){
        return new int[] { -2 };
      }
      for(int i = 0; i<input2; i++){
        if(input1[i]<0){
          return new int[] { -1 };
        }
      }
      List<int> list = new List<int>(input1);
      list.Add(input3);
      list.Sort();

      return list.ToArray();
    }
  }
  class Solution{
    static void Main(String[] args){
      int[] input1 = {2,5,8,4,1};
      int input2 = 5;
      int input3 = 9;

      int[] output1 = Logic.op(input1, input2, input3);
      foreach(int val in output1){
        Console.Write(val+ " ");
      }
    }
  }
}
