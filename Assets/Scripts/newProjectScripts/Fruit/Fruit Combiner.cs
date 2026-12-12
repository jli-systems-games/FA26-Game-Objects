using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class FruitCombiner : MonoBehaviour
{
   private int _layerindex;
   private FruitInfo _info;

   private void Awake()
   {
      _info = GetComponent<FruitInfo>();
      _layerindex = gameObject.layer;
   }
}
