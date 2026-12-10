
while (true)
{
    Console.WriteLine("Witaj w programie" +
                      "1 - silnia" +
                      "2 - pole kwadratu" +
                      "3 - pole prostokąta" +
                      "4 - pole trójkąta" +
                      "5 - pole koła" +
                      "0 - wyjście");
    switch (ParseInt(Console.ReadLine()))
    {
        case 1:
            Silnia(ParseInt("Podaj a"));
            break;
        case 2:
            PoleKwadratu(ParseDouble("Podaj a"));
            break;
        case 3:
            PoleProstokata(ParseDouble("Podaj a"), ParseDouble("Podaj b"));
            break;
        case 4:
            PoleTrojkata(ParseDouble("Podaj a"), ParseDouble("Podaj h"));
            break;
        case 5:
            PoleKola(ParseDouble("Podaj r"));
            break;
        case 6:
            Environment.Exit(0);
            break;
        default:
            break;
    }
}

int ParseInt(string tekst)
{
    while (true)
    {
        Console.WriteLine(tekst);
        if (int.TryParse(Console.ReadLine(), out int result)) return result;
    }
}
double ParseDouble(string tekst)
{
    while (true)
    {
        Console.WriteLine(tekst);
        if (double.TryParse(Console.ReadLine(), out double result)) return result;
    }
}
double PoleKola(double r)
{
    return 3.14 * r * r;
}
double PoleTrojkata(double a, double h)
{
    return 0.5 * a * h;
}
double PoleKwadratu(double a)
{
    return a*a;
}
double PoleProstokata(double a, double b)
{
    return a*b;
}
int Silnia(int a)
{
    if (a == 1)
    {
        return 1;
    }
    else
    {
        return Silnia(a - 1) * a;
    }
}