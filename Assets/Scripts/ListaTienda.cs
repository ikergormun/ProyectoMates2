using UnityEngine;

public class ListaTienda : MonoBehaviour
{
    // De momento el valor es un string; luego será la clase de las criaturas.
    private readonly ABB<ClavePrecio, string> catalogo = new ABB<ClavePrecio, string>();

    void Start()
    {
        Debug.Log("--- Árbol vacío ---");
        Debug.Log("Borrar en árbol vacío: " + catalogo.Eliminar(new ClavePrecio(10, 1)));
        Mostrar();

        // El ID es igual al precio solo para que la prueba sea sencilla
        int[] precios = { 50, 30, 70, 20, 40, 60, 80 };
        for (int i = 0; i < precios.Length; i++)
            catalogo.Insertar(new ClavePrecio(precios[i], precios[i]), "Criatura de " + precios[i]);

        Debug.Log("--- Árbol inicial ---");
        Mostrar();

        Borrar(20);
        Borrar(30);
        Borrar(50);

        Debug.Log("--- Recorridos ---");
        string texto = "";
        catalogo.RecorrerInOrden(v => texto += v + " | ");
        Debug.Log("In-Orden: " + texto);

        texto = "";
        catalogo.RecorrerPreOrden(v => texto += v + " | ");
        Debug.Log("Pre-Orden: " + texto);

        texto = "";
        catalogo.RecorrerPostOrden(v => texto += v + " | ");
        Debug.Log("Post-Orden: " + texto);
    }

    private void Borrar(int precio)
    {
        ResultadoBorrado resultado = catalogo.Eliminar(new ClavePrecio(precio, precio));
        string mensaje = "No se ha encontrado";

        if (resultado == ResultadoBorrado.Hoja) mensaje = "CASO 1: eliminado un nodo hoja";
        else if (resultado == ResultadoBorrado.UnHijo) mensaje = "CASO 2: eliminado un nodo con un hijo";
        else if (resultado == ResultadoBorrado.DosHijos) mensaje = "CASO 3: eliminado un nodo con dos hijos (sustituido por su sucesor)";

        Debug.Log(mensaje + " -> " + precio);
        Mostrar();
    }

    private void Mostrar()
    {
        Debug.Log(catalogo.Dibujar() +
                  "\nCantidad: " + catalogo.Cantidad +
                  " | Altura: " + catalogo.Altura() +
                  " | Equilibrado: " + catalogo.EstaEquilibrado());
    }
}