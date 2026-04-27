using UnityEngine;

public class Ejercicio10 : MonoBehaviour
{
    //IA ENEMIGA BASICA

    public bool vioAlJugador = true;
    public float distancia = 40.0f;
    public float distanciaMinima = 50.0f;

    void Start()
    {
        Debug.Log(vioAlJugador ? distancia <= distanciaMinima ? "Atacar" : "Perseguir" : "Patrullar");
    }

}
