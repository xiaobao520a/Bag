using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DragIcon : MonoBehaviour
{
    [SerializeField]private Image imgIcon;

    public void Init(Sprite sprite)
    {
        imgIcon.sprite=sprite;
    }
}
