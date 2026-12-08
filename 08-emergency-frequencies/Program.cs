string signal = "CRIMSON";
string signalMessage = "";

// TODO: Lag switch med kombinerte case-labels.

switch (signal)
{
    case "RED":
    case "CRIMSON":
    case "SCARLET":
        signalMessage = "Evacuate deck";
        break;
    case "AMBER":
    case "YELLOW":
        signalMessage = "Prepare crew";
        break;
    case "GREEN": 
        signalMessage = "No emergency";
        break;
    default:
        signalMessage = "Unknown signal";
        break;
}

Console.WriteLine(signalMessage);