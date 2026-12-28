using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PetObject : MonoBehaviour
{
    private bool _insideBasket;

    public bool IsInsideBasket
    {
        get => _insideBasket;
        set => _insideBasket = value;
    }
}
