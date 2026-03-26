using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum ContactState
{
    None = 0,
    Any = 0b111,
    Enter = 0b100,
    Stay = 0b010,
    Exit = 0b001,
}
