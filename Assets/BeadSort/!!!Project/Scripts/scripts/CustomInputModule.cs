using UnityEngine;
using UnityEngine.EventSystems;

public class CustomInputModule : StandaloneInputModule
{
    public static bool BlockInput { get; set; } = false;

    public override void Process()
    {
        if (!BlockInput)
        {
            base.Process();
        }
    }
}
