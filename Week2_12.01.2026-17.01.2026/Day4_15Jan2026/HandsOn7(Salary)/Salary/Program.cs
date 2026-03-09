using System;

namespace cal{
  class Logic{
    public static int Calculate(int salary, int days){
      if(salary>10000){
        return -2;
      }
      else if(salary<0){
        return -1;
      }
      else if(days>31 || days<0){
        return -3;
      }
      int da = (salary*75)/100;
      int hra = (salary*50)/100;
      int grossSalary = salary + da + hra;
      return grossSalary;
    }
  }
  class Solution{
    static void Main(String[] args){
      int salary = 10000;
      int days = 31;
      int output1 = Logic.Calculate(salary, days);
      Console.Write(output1);
    }
  }
}
