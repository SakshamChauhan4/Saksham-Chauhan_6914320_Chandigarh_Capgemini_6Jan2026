using System;

namespace squares{
  class Squares{
    public static int squaresOfSquares(int input1){
      if(input1<0){
        return -1;
      }

      int sum = 0;
      while(input1>0){
        int digit = input1%10;
        input1 /= 10;
        if(digit%2==0){
          sum = sum + (digit*digit);
        }
      }
      return sum;
    }
  }
  class Program{
    static void Main(String[] args){
      int input1 = 67735211;
      int result = Squares.squaresOfSquares(input1);
      Console.WriteLine(result);
    }
  }
}
