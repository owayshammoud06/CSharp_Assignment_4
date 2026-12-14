using System;

class Program
{
    static void PrintWelcomeMessage()
    {
        Console.WriteLine("Welcome to the Library!");
    }

    static void PrintBookTitle(string title)
    {
        Console.WriteLine("Book title: " + title);
    }

    static void AddBonusPages(int pages)
    {
        pages += 50;
    }

    static void ApplyDiscount(double[] prices)
    {
        prices[0] -= 5;
    }

    static void AddBonusPagesByRef(ref int pages)
    {
        pages += 50;
    }

    // 08 Replacing an array
    static void ReplaceArray(ref double[] prices)
    {
        prices = new double[] { 10.0, 12.5, 15.0 };
    }

    // 09 Optional parameters
    static void PrintBookInfo(string title, int pages = 300)
    {
        Console.WriteLine($"Title: {title}, Pages: {pages}");
    }

    static void Main(string[] args)
    {
        // 01 Prices
        double[] prices = [25.5, 40.0, 33.75];
        Console.WriteLine(prices[1]); // 40

        // 02 Shelf copies
        int[,] shelfCopies = { { 3, 5 }, { 1, 4 } };
        Console.WriteLine(shelfCopies[1, 0]); // 1

        // 03 Welcome message
        PrintWelcomeMessage();

        // 04 Book title
        PrintBookTitle("Clean Code");

        // 05 Bonus pages
        int pages = 400;
        AddBonusPages(pages);
        Console.WriteLine(pages); // 400 (Passed by value: modifies a copy)

        // 06 Price discount
        double[] Prices = [25.5, 40.0];
        ApplyDiscount(Prices);
        Console.WriteLine(Prices[0]); // 20.5 (Array is a reference type: points to the same array on the heap)

        // 07 Passing an integer by reference
        int Pages = 400;
        AddBonusPagesByRef(ref Pages);
        Console.WriteLine(Pages); // 450 (Passed by ref: modifies the original variable)

        // 08 Replacing an array
        ReplaceArray(ref Prices);
        Console.WriteLine(Prices.Length); // 3

        // 09 Optional parameters
        PrintBookInfo("Design Patterns");      // Uses default pages = 300
        PrintBookInfo("Clean Code", 464);      // Uses passed pages = 464

        // 10 Named arguments
        PrintBookInfo(pages: 520, title: "The Pragmatic Programmer");
    }
}