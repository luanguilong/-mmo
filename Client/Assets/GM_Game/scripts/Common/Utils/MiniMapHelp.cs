using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MiniMapHelp : MonoBehaviour
{
    public static MiniMapHelp instance;
    private void Awake()
    {
        //
        instance = this;
    }
}
