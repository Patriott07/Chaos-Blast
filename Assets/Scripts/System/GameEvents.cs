using System;
using UnityEngine;
using System.Collections.Generic;

public class GameEvents : MonoBehaviour
{
    public static Action<List<string>> OnListJawabanChange;
    public static Action OnBlockJawabanRender;
    public static Action<float> OnPlayerGuestTrue;

    

}
