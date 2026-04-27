using UnityEngine;

public class Ejercicio20 : MonoBehaviour
{
    //Reto final


    void Start()
    {
        print(EvaluateAction(40, true, true));
    }
    string EvaluateAction(int health, bool enemyNear, bool hasPotion)
    {
        /*
        if (enemyNear)
        {
            if (health > 40)
            {
                return "Attack";
            }
            else if (hasPotion)
            {
                return "Heal";
            }
            else if (!hasPotion)
            {
                return "Escape";
            }
        }
        else
        {
            return "Wait";
        }
        */


        return enemyNear ? health > 40 ? "Attack" : hasPotion ? "Heal" : "Escape" : "Wait";

    }
}

