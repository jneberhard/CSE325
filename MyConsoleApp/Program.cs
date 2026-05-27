Console.WriteLine("Hello, World!");
Console.WriteLine("The current time is " + DateTime.Now);
DateTime today = DateTime.Today;
DateTime christmas = new DateTime(today.Year, 12, 25);
if (today > christmas)
{
    christmas = new DateTime(today.Year + 1, 12, 25);
}
int daysUntilChristmas = (christmas - today).Days;

Console.WriteLine($"There are {daysUntilChristmas} days until the next Christmas.");