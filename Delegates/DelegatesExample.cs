namespace Delegates
{
    internal class DelegatesExample
    {
        delegate void VoidDelegateWithoutParameters();
        delegate void VoidDelegateWithStringParameter(string @string);
        delegate bool BoolDelegateWithIntParameters(int int1, int int2);

        public void Func1()
        {
            Console.WriteLine("Func1");
        }
        public void Func2(string param)
        {
            Console.WriteLine(param);
        }

        public bool Func3(int int1, int int2)
        {
            return int1 == int2;
        }

        BoolDelegateWithIntParameters? Delegate3 { get; set; }


        public void Test()
        {
            VoidDelegateWithoutParameters? delegate1 = Func1;
            delegate1?.Invoke(); // wywołanie metody Func1 za pomocą delegata
            delegate1(); // wywołanie metody Func1 za pomocą delegata (skrócona forma), wyjątek jesli delegate1 jest null

            delegate1 = null;
            if (delegate1 != null)
                delegate1();
            delegate1?.Invoke(); // ? - wywołanie warunkowe, jeśli delegate1 jest null to nie wywoła metody


            VoidDelegateWithStringParameter delegate2 = new VoidDelegateWithStringParameter(Func2);
            delegate2.Invoke("Hello, world!"); // wywołanie metody Func2 za pomocą delegata


            Delegate3 = Func3;

            for (int i = 0; i < 5; i++)
            {
                for (int j = 0; j < 5; j++)
                {
                    bool result = Delegate3(i, j);
                    Console.WriteLine($"i: {i}, j: {j}, result: {result}");
                }
            }


            for (int i = 0; i < 5; i++)
            {
                Run(Func1);
                Console.ReadLine();
            }
        }

        //funkcja przyjmująca jako parametr delegat VoidDelegateWithoutParameters, który reprezentuje metodę bez parametrów i bez wartości zwracanej
        private void Run(VoidDelegateWithoutParameters someFunction)
        {
            if (DateTime.Now.Second % 2 == 0)
            {
                someFunction();
            }
        }

    }
}
