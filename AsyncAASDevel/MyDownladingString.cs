using System.Diagnostics;
using System.Net;

namespace AsyncAASDevel;

internal class MyDownladingString
{
    private static readonly HttpClient _httpClient = new HttpClient();
    Stopwatch sw = new Stopwatch();
    public void DoRun()
    {
        const int LargeNumber = 6_000_000;
        sw.Start();

        //Synchronous
        //int t1 = CountCharacters(1, "http://www.microsoft.com");
        //int t2 = CountCharacters(2, "http://www.aasdevel.com");

        //Asynchronous
        //Task<int> t1 = CountCharacters(1, "http://www.microsoft.com");
        //Task<int> t2 = CountCharacters(2, "http://www.aasdevel.com");
        Task<int> t1 = CountCharactersAsync(1, "http://www.microsoft.com");
        Task<int> t2 = CountCharactersAsync(2, "http://www.aasdevel.com");

        CountToALargeNumber(1, LargeNumber);
        CountToALargeNumber(2, LargeNumber);
        CountToALargeNumber(3, LargeNumber);
        CountToALargeNumber(4, LargeNumber);

        Console.WriteLine($"Chars in http://www.microsoft.com: {t1.Result}");
        Console.WriteLine($"Chars in http://www.aasdevel.com: {t2.Result}");
    }

    //Synchronous
    //private int CountCharacters(int id, string url)
    //{
    //    WebClient wc1 = new WebClient();
    //    Console.WriteLine($"Starting call {id} : " +
    //        $"{sw.Elapsed.TotalMilliseconds,4:N0}ms");
    //    string result = wc1.DownloadString(new Uri(url));
    //    Console.WriteLine($"Call {id} completed: " +
    //        $"{sw.Elapsed.TotalMilliseconds,4:N0}ms");

    //    return result.Length;
    //}

    //Asynchronous
    //private async Task<int> CountCharacters(int id, string uri)
    //{
    //    WebClient wc1 = new WebClient();
    //    Console.WriteLine($"Starting call {id} : " +
    //        $"{sw.Elapsed.TotalMilliseconds,4:N0}ms");
    //    string result = await wc1.DownloadStringTaskAsync(new Uri(uri));
    //    Console.WriteLine($"Call {id} completed: " +
    //        $"{sw.Elapsed.TotalMilliseconds,4:N0}ms");

    //    return result.Length;
    //}

    private async Task<int> CountCharactersAsync(int id, string uriString)
    {
        try
        {
            Console.WriteLine($"String call {id} : " + $"{sw.Elapsed.TotalMilliseconds, 4:N0}ms");
            string result = await _httpClient.GetStringAsync(uriString);
            Console.WriteLine($"Call {id} completed: " + $"{sw.Elapsed.TotalMilliseconds,4:N0}ms");
            return result.Length;
        }
        catch(HttpRequestException ex)
        {
            Console.WriteLine($"Call {id} failed: {ex.Message}");
            return - 1;
        }
    }

    private void CountToALargeNumber(int id, int value)
    {
        for (int i = 0; i < value; i++);

        Console.WriteLine($"End counting {id} :" +
            $"{sw.Elapsed.TotalMilliseconds,4:N0}ms");
    }
}
