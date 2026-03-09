using System;

namespace inputOp
{
    class Logic{
      public static int op(int input1, int input2, int input3){
        if(input1<0 || input2<0){
          return -1;
        }
        switch (input3)
        {
          case 1:
            return input1+input2;
          case 2:
            return input1-input2;
          case 3:
            return input1*input2;
          case 4:
            return input1/input2;
            default:
            return -2;
        }
      } 
    }
    class Solution{
      static void Main(String[] args){
        int input1 = 100;
        int input2 = 5;
        int input3 = 3;

        int output = Logic.op(input1,input2,input3);
        Console.Write(output);
      }
    }
}
