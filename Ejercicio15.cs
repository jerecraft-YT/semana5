using UnityEngine;

public class Ejercicio15 : MonoBehaviour
{
    //Estado del enemigo
    string accion;
    public bool vioAlJugador = true;
    public float distancia = 40.0f;
    public float distanciaMinima = 50.0f;
    public float energia = 100.0f;
    public float energiaParaAtaque = 50.0f;

    void Start()
    {
        accion = vioAlJugador && energia >= energiaParaAtaque ? distancia <= distanciaMinima ? "Atacar" : "Perseguir" : "Esperar";
        //solo debug
        print(accion);
    }
}
