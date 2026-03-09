using System;
namespace avg{
  class Average{
    public static double averageOfN(double input1){
      if(input1<0){
        return -1;
      }
      else if(input1>500){
        return -2;
      }
      double sum = 0;
      double count = 0;
      for(double i = 1; i<=input1; i++){
        if(i%5==0){
          sum += i;
          count++;
        }
      }
      double result = sum/count;
      return result;
    }
  }
  class Program{
    static void Main(String[] args){
      double input1 = 10000;
      double sol = Average.averageOfN(input1);
      Console.WriteLine(sol);
    }
  }
}

