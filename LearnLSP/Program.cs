// See https://aka.ms/new-console-template for more information
using LearnLSP;

Console.WriteLine("Learn Liskov Substitution Principle");

ParentClass P = new ParentClass();
P.A();
P.B();

ChildClass C = new ChildClass();
C.A();
C.B();

ParentClass P1 = new ChildClass();
P1.A();
P1.B();