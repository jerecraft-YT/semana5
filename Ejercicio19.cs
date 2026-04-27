using UnityEngine;

public class Ejercicio19 : MonoBehaviour
{
    //Metodo de clasificacion compleja


    void Start()
    {
        print("tu rango es: " + GetRank(300, 0) );
    }

    string GetRank(int score, int deaths)
    {
        return score > 500 && deaths == 0 ? "S" : score > 300 ? "A" : "B";
    }
}
