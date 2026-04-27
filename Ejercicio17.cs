using UnityEngine;

public class Ejercicio17 : MonoBehaviour
{
    //Metodo de apertura inteligente


    void Start()
    {
        print("puedes abrir la puerta? " + CanOpenDoor(true, false, 5, false));
    }

    bool CanOpenDoor(bool masterKey,bool normalKey,int level,bool enemyNear)
    {
        return (masterKey || (normalKey && level >= 5)) && !enemyNear ? true : false; 
    }
}
