for (int cycle = 1; cycle <= 30; cycle++)
{
    // TODO: Skriv riktig resultat for cycle.
    if (cycle % 4 == 0 && cycle % 6 == 0)
        Console.WriteLine("FULL SERVICE");
    else if  (cycle % 4 == 0)
        Console.WriteLine("FILTER SERVICE");
    else if (cycle % 6 == 0)
        Console.WriteLine("THRUSTER SERVICE");
    else
        Console.WriteLine(cycle);
}
