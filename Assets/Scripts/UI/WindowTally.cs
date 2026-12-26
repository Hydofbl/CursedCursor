using System.Collections.Generic;
using UnityEngine;

// How many of her windows the player has closed, on the desktop and in the fights, and which ones were left open.
internal static class WindowTally
{
    internal static int Run, Session;
    // Text keys of the windows that follow the player into the first fight. At most three.
    internal static readonly List<string> Left = new();

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void Forget() { Run = Session = 0; Left.Clear(); }

    internal static void Count() { Run++; Session++; }
}
