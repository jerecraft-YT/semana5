using UnityEngine;

public class Ejercicio18 : MonoBehaviour
{
    //Metodo con doble ternario
    void Start()
    {
        print("El tipo de ataque es " + GetAttackType(9));
    }

    string GetAttackType(float distance)
    {
        return distance < 2 ? "Melee" : distance < 8 ? "Range" : "Idle";
    }
}
