using UnityEngine;

public class Ejercicio11 : MonoBehaviour
{
    // ESTADO VISUAL DE SALUD

    string estado;
    public int vida = 10;
    void Start()
    {
        estado = vida > 50 ? "Estable" : vida > 20 && vida <= 50 ? "Herido" : "Critico";
        //para mostrar el estado
        print(estado);
    }

}
