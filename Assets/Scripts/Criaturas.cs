using UnityEngine;

public class Criaturas : MonoBehaviour
{
    public string nombre;
    public string descripcion;

    public int ataque;
    public int velocidad;
    public int defensa;

    public int precio;

    public Criaturas(
        string nombre,
        string descripcion,
        int ataque,
        int velocidad,
        int defensa,
        int precio)
    {
        this.nombre = nombre;
        this.descripcion = descripcion;
        this.ataque = ataque;
        this.velocidad = velocidad;
        this.defensa = defensa;
        this.precio = precio;
    }
}