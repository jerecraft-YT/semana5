using UnityEngine;

public class Ejercicio14 : MonoBehaviour
{
    //Multiplicador de daño
    public bool critico = true;
    public bool enemigoVulnerable = true;
    float multiplicadorDaño = 1.0f;

    void Start()
    {
        multiplicadorDaño = critico && enemigoVulnerable ? 2.0f : critico ? 1.5f : 1.0f;
        //DEBUG
        print("Daño x" + multiplicadorDaño);
    }
}
