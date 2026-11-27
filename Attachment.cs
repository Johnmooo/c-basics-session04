using System;

    // ---------------------------------------------------------------
    // 1
    // ---------------------------------------------------------------
double[] prices = { 25.5, 40.0, 33.75 };
Console.WriteLine(prices[1]);

    // ---------------------------------------------------------------
    // 2
    // ---------------------------------------------------------------
   int[,] shelfCopies =
{
    {3, 5},
    {1, 4}
};

Console.WriteLine(shelfCopies[1, 0]);
    
    // ---------------------------------------------------------------
    //3
    // ---------------------------------------------------------------
   static void PrintWelcomeMessage()
{
    Console.WriteLine("Welcome to the Library!");
}

PrintWelcomeMessage();

    // ---------------------------------------------------------------
    // 4
    // ---------------------------------------------------------------
    static void PrintBookTitle(string title)
{
    Console.WriteLine("Book title: " + title);
}

PrintBookTitle("Clean Code");

    // ---------------------------------------------------------------
    // 5
    // ---------------------------------------------------------------
    static void AddBonusPages(int pages)
{
    pages += 50;
}

int pages = 400;
AddBonusPages(pages);

Console.WriteLine(pages);

    // ---------------------------------------------------------------
    // Q06: passing an array (reference type)
    // ---------------------------------------------------------------
    static void ApplyDiscount(double[] prices)
{
    prices[0] -= 5;
}

double[] prices1 = { 25.5, 40.0 };

ApplyDiscount(prices);

Console.WriteLine(prices[0]);

    // ---------------------------------------------------------------
    // 7
    // ---------------------------------------------------------------
    static void AddBonusPagesByRef(ref int pages)
{
    pages += 50;
}

int pages1 = 400;

AddBonusPagesByRef(ref pages1);

Console.WriteLine(pages);

    // ---------------------------------------------------------------
    // 8
    // ---------------------------------------------------------------
   static void ReplaceArray(ref double[] prices)
{
    prices = new double[] { 10.0, 12.5, 15.0 };
}

double[] prices2 = { 25.5, 40.0 };

ReplaceArray(ref prices2);

Console.WriteLine(prices.Length);

    // ---------------------------------------------------------------
    // 9
    // ---------------------------------------------------------------
   static bool TryGetPrice(string title, out double price)
{
    if (title == "Clean Code")
    {
        price = 25.5;
        return true;
    }

    price = 0;
    return false;
}

if (TryGetPrice("Clean Code", out double price))
{
    Console.WriteLine(price);
}

    // ---------------------------------------------------------------
    // 10
    // ---------------------------------------------------------------
    static void PrintBookInfo(string title, int pages = 300)
{
    Console.WriteLine($"Title: {title}, Pages: {pages}");
}

PrintBookInfo("Clean Code");
PrintBookInfo("Clean Code", 464);
    // ---------------------------------------------------------------
    // 11
    // ---------------------------------------------------------------
   PrintBookInfo(pages: 500, title: "Clean Code");

    // ---------------------------------------------------------------
    // 12
    // ---------------------------------------------------------------
   static void PrintAllTitles(params string[] titles)
{
    foreach (string title in titles)
    {
        Console.WriteLine(title);
    }
}

PrintAllTitles(
    "Clean Code",
    "The Pragmatic Programmer",
    "Design Patterns"
);