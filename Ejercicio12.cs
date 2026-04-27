using UnityEngine;

public class Ejercicio12 : MonoBehaviour
{
    //ACCESO A ZONA ESPECIAL
    public bool estaEnCombate = false;
    public int nivel = 20;
    public bool tieneVIP = true;
    string tieneAcceso;

    void Start()
    {
        tieneAcceso = (nivel >= 10 || tieneVIP) && !estaEnCombate ? "Acceso permitido" : "Acesso denegado";
        //Solo por debug
        print(tieneAcceso);
    }
}
