using System;

namespace factors{
  class Logic{
    public double cal(double input1, double input2){
      if(input1<0){
        return -1;
      }
      else if(input2>32627){
        return -2;
      }
      double sum = 0;
      for(double i = input1; i<= input2; i=i+input1){
        sum += i;
      }
      return sum;
    }
  }
  class Solution{
    static void Main(String[] args){
      double input1 = 3;
      double input2 = 32627;
      Logic a = new Logic();
      double output1 = a.cal(input1, input2);
      Console.Write(output1);
    }
  }
}
