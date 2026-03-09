// See https://aka.ms/new-console-template for more information
using System;
namespace Interface1
{
    interface inter1{
      void f1();
    }
    interface inter2{
      void f1();
    }
    class c : inter1,inter2{
      void inter1.f1(){
        Console.WriteLine("First interface");
      }
      void inter2.f1(){
        Console.WriteLine("Second interface");
      }

    }
    class Process {
      static void Main(String[] args){
        c obj1 = new c();
        inter1 obj2 = (inter1) obj1;
        inter2 obj3 = (inter2) obj1;
        obj2.f1();
        obj3.f1();
        Console.WriteLine(obj2.GetType());
        Console.WriteLine(obj3.GetType());
      }
    }
}
