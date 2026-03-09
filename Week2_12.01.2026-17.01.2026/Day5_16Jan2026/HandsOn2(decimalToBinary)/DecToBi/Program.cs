using System;
using System.Collections.Generic;

namespace calculate{
  class Logic{
    public int[] convert(int input1){
      if(input1<0){
        return new int[] { -1 };
      }
      List<int> list = new List<int>();
      while(input1>0){
        list.Add(input1%2);
        input1 /= 2;
      }
      list.Reverse();
      return list.ToArray();
    }
  }
  class Solution{
    static void Main(String[] args){
      int input1 = 9;
      Logic a = new Logic();
      int[] output1 = a.convert(input1);
      foreach (int val in output1)
      {
          Console.Write(val + " ");
      }
    }
  }
}
