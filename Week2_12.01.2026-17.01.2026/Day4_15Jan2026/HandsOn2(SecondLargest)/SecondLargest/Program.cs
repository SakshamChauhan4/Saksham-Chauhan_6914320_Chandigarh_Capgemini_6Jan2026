using System;

namespace operation{
  class Logic{
    public static int secondLargest(int[] input1, int input3){
      if(input3<0){
        return -2;
      }
      for(int i = 0; i<input3; i++){
        if(input1[i]<0){
          return -1;
        }
      }
      Array.Sort(input1);
      return input1[input3-2];
    }
  }
  class Solution{
    static void Main(String[] args){
      int[] input1 = {2,3,4,1,9};
      int input3 = 5;

      int output1 = Logic.secondLargest(input1, input3);
      Console.Write(output1);
    }
  }
}
