using UnityEngine;

public class Ejercicio16 : MonoBehaviour
{
    //Metodo de estado del jugador

    void Start()
    {
        print(GetPlayerState(10,30));
    }

    string GetPlayerState(int health, int stamina)
    {
        return health <= 0 ? "Dead" : stamina < 20 ? "Tired" : "Ready";
    }
}
