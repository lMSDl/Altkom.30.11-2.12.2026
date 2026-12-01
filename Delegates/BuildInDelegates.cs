namespace Delegates
{
    internal class BuildInDelegates
    {
        void Add(int a, float b)
        {
            Console.WriteLine(a + b);
        }

        bool SubstractAndCompare(int a, float b)
        {
            var result = a - b;
            Console.WriteLine(result);
            return a == b;
        }


        //delegate void Method1Delegate(int a, float b);
        //delegate bool Method2Delegate(int a, float b);
        //void Method(Method1Delegate method1, Method2Delegate method2)

        //Action - delegat, który nie zwraca wartości i może przyjmować parametry
        //Func - delegat, który zwraca wartość i może przyjmować parametry
        void Method(Action<int, float> method1, Func<int, float, bool> method2)
        {
            for (int i = 0; i < 5; i++)
            {
                for (float j = 0; j < 5; j++)
                {
                    method1(i, j);
                    if (method2(i, j))
                    {
                        Console.WriteLine("Equal");
                    }
                }
            }
        }

        public void Test()
        {
            Method(Add, SubstractAndCompare);
        }
    }
}
