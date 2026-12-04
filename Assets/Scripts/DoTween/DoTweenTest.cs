using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

public class DoTweenTest : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
       transform.DOScale(1.2f,0.3f).SetLoops(-1,LoopType.Yoyo).SetEase(Ease.OutBack);
    }
   
}
