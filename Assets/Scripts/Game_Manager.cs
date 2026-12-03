using UnityEngine;
using UnityEngine.UI;

public class Game_Manager : MonoBehaviour
{
    public int coinsCollected;
    public GameObject coinsCounter;


    public void CollectCoint()
    {
        coinsCounter.transform.GetChild(coinsCollected).GetComponent<Image>().color = Color.white;
        coinsCollected++;
    }




    //GetChild(int)
   

    //childCount ()

    //hijos.imagen.color=Color.white;
    //hijos.imagen.alpha = 1;

}

