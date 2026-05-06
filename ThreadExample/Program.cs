Thread myThread = new Thread(new ThreadStart(new ThreadStart(MyThreadMethod));

myThread.Start();

Console.WriteLine("Hello From Main Thread");

Console.WriteLine("Hello From Main Thread");

static void MyThreadMethod()
{
    Console.WriteLine("Hello From My Custom");
}
