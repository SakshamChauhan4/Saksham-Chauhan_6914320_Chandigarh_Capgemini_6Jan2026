using System;
using System.Collections.Generic;

namespace array{
  class Process{
    public static int[] removeElement(int[] input1, int input2, int input3){
      if(input2 < 0){
        return new int[]{ -2 };
      }
      for(int i = 0; i<input2; i++){
        if(input1[i]<0){
          return new int[]{ -1 };
        }
      }
      List<int> list = new List<int>();
      for(int i = 0; i<input2; i++){
        list.Add(input1[i]);
      }

    if(!list.Contains(input3)){
      return new int[]{ -3 };
    }
    list.Remove(input3);
    list.Sort();
    return list.ToArray();
  }
  }
  class Program{
    static void Main(String[] args){
      int[] input1 = {54,26,78,32,55};
      int input2 = 5;
      int input3 = 78;
      int[] output = Process.removeElement(input1, input2, input3);
      foreach(int val in output){
        Console.Write(val + " ");
      }
    }
  }
}
