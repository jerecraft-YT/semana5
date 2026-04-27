using UnityEngine;

public class Ejercicio13 : MonoBehaviour
{
    //Tipo de movimiento
    string estado;
    public int stamina = 100;


    void Start()
    {
        estado = stamina > 70 ? "Sprint" : stamina > 30 ? "Run" : "Walk";
        //Solo debug
        print(estado);
    }
}
