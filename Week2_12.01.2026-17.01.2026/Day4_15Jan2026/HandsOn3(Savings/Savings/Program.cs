using System;
namespace Savings
{
    class Logic{
      public static int savings(int input1, int input2){
        if(input1>9000){
          return -1;
        }
        if(input1<0){
          return -2;
        }
        if(input2<0){
          return -4;
        }
        int salary = input1;
        if(input2==31){
          salary += 500;
        }
        int foodExpense = (salary * 50)/100;
        int travelExpense = (salary * 20)/100;
        int saved = salary - foodExpense - travelExpense;

        return saved; 
      }
    }
    class Solution{
      static void Main(String[] args){
        int input1 = 9000;
        int input2 = 31;
        int output1 = Logic.savings(input1, input2);
        Console.Write(output1);
      }
    }
}
