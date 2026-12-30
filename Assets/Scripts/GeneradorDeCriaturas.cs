using System.Collections.Generic;
using UnityEngine;

public class GeneradorDeCriaturas : MonoBehaviour
{
    public List<Criaturas> criaturas = new List<Criaturas>();

    void Start()
    {
        GenerarCriaturas();
    }

    public void GenerarCriaturas()
    {
        criaturas.Clear();

        for (int i = 1; i <= 150; i++)
        {
            string nombre = "Criatura" + i;
            string descripcion = "Descripcion" + i;

            // Estadisticas progresivas

            int ataque = 5 + (i - 1) * 145 / 149;
            int velocidad = 2 + (i - 1) * 98 / 149;
            int defensa = 3 + (i - 1) * 147 / 149;

            // Precio entre 100 K y 50.000 K

            int precio = 100 + (i - 1) * 49900 / 149;

            Criaturas criatura = new Criaturas(
                nombre,
                descripcion,
                ataque,
                velocidad,
                defensa,
                precio
            );

            criaturas.Add(criatura);
        }

        Debug.Log("Se ha comprado esta criatura, ya no es posible adquirirla" + criaturas.Count + " criaturas.");
    }
}
