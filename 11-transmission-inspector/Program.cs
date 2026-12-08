string transmission = "AB#CD##EF";
int interferenceCount = 0;

// TODO: Bruk foreach over transmission.

foreach (char chars in transmission)
{
    if  (chars == '#')
    {
        interferenceCount++;
    }
}

Console.WriteLine($"Interference markers: {interferenceCount}");
