using System;

namespace password{
  class Logic{
    public int pass(int[] input1, int input2){
      for(int i = 0; i<input2; i++){
        if(input1[i]<0){
          return -1;
        }
      }
      if(input2<0){
        return -2;
      }
      int evenSum = 0;
      int oddSum = 0;
      for(int i = 0; i<input2; i++){
        if(input1[i]%2==0){
          evenSum += i;
        }
        else if(input1[i]%2!=0){
          oddSum += i;
        }
      }
      int average = (evenSum+oddSum)/2;
      
      return average;
    }
  }
  class Solution{
    static void Main(String[] args){
      int[] input1 = {1,2,4,5,6,8};
      int input2 = 6;
      Logic a = new Logic();
      int output1 = a.pass(input1, input2);

      Console.Write(output1);
    }
  }
}
