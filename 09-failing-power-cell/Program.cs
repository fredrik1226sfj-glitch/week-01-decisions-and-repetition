int charge = 23;
int drainPerCycle = 5;

// TODO: Bruk while til å simulere utladingen.

while (charge > 0)
{
    charge  -= drainPerCycle;
    Console.WriteLine($"Cell drained {drainPerCycle}% and is now at {charge}%.");
}

Console.WriteLine("Power cell offline.");
