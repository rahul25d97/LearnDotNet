namespace LearnLSP
{
    internal class ChildClass:ParentClass
    {
        public new void A()
        {
            Console.WriteLine("This is Child A");
        }

        public new void B()
        {
            Console.WriteLine("This is Child B");
        }
    }
}
