using System;

namespace findingYear{
  class Logic{
    public int leap(int input1){
      if(input1<0){
        return -1;
      }
      if((input1 % 4 == 0 || input1%100 != 0)||(input1%400==0)){
        return 1;
      }
      else{
        return 0;
      }
    }
  }
  class Solution{
    static void Main(String[] args){
      int input1 = 2024;
      Logic a = new Logic();
      int output1 = a.leap(input1);
      Console.Write(output1);
    }
  }
}
