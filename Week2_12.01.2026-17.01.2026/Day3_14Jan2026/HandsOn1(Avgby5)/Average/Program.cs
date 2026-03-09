using System;

namespace Average{
  class Average{
    public static double averageofinput(int input1){
      if(input1 < 0){
        return -1;
      }
      int sum = 0;
      int count = 0;
      for(int i = 1; i <= input1; i++){
        if(i%5 == 0){
          sum += i;
          count++;
        }}
        if(count == 0){
          return 0;
        }
        return (double)sum/count;
    }
  }

   class Program{
    static void Main(String[] args){
      int input1 = 100;
      double result = Average.averageofinput(input1);
      Console.WriteLine(result);
    }
  }
}
