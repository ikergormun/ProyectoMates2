
using System;
using System.Text;

public enum ResultadoBorrado { NoEncontrado, Hoja, UnHijo, DosHijos }

// Árbol Binario de Búsqueda: menores a la izquierda, mayores a la derecha.
// No usa recursión ni colecciones de C#: las pilas son arrays propios.
public class ABB<TClave, TValor> where TClave : IComparable<TClave>
{
    private class Nodo
    {
        public TClave Clave;
        public TValor Valor;
        public Nodo Izq;
        public Nodo Der;
        public int Altura; // solo se actualiza al medir el árbol

        public Nodo(TClave clave, TValor valor)
        {
            Clave = clave;
            Valor = valor;
        }
    }

    private Nodo raiz;
    private int cantidad;

    public int Cantidad => cantidad;
    public bool EstaVacio => raiz == null;
    public int UltimasComparaciones { get; private set; }

    // Devuelve false si la clave ya existe
    public bool Insertar(TClave clave, TValor valor)
    {
        Nodo padre = null;
        Nodo actual = raiz;
        int cmp = 0;

        while (actual != null)
        {
            cmp = clave.CompareTo(actual.Clave);
            if (cmp == 0) return false;
            padre = actual;
            if (cmp < 0)
            {
                actual = actual.Izq;
            }
            else
            {
                actual = actual.Der;
            }
        }

        Nodo nuevo = new Nodo(clave, valor);
        if (padre == null) raiz = nuevo;
        else if (cmp < 0) padre.Izq = nuevo;
        else padre.Der = nuevo;

        cantidad++;
        return true;
    }

    public bool Buscar(TClave clave, out TValor valor)
    {
        UltimasComparaciones = 0;
        Nodo actual = raiz;

        while (actual != null)
        {
            UltimasComparaciones++;
            int cmp = clave.CompareTo(actual.Clave);
            if (cmp == 0)
            {
                valor = actual.Valor;
                return true;
            }
            if (cmp < 0)
            {
                actual = actual.Izq;
            }
            else
            {
                actual = actual.Der;
            }
        }

        valor = default;
        return false;
    }

    public ResultadoBorrado Eliminar(TClave clave)
    {
        Nodo padre = null;
        Nodo actual = raiz;

        while (actual != null)
        {
            int cmp = clave.CompareTo(actual.Clave);
            if (cmp == 0) break;
            padre = actual;
            if (cmp < 0)
            {
                actual = actual.Izq;
            }
            else
            {
                actual = actual.Der;
            }
        }

        if (actual == null) return ResultadoBorrado.NoEncontrado; // o árbol vacío

        // Se apunta antes de borrar, para saber después qué caso ha sido
        bool teniaDosHijos = actual.Izq != null && actual.Der != null;

        // CASO 3: dos hijos. Se copia el sucesor (el menor de la derecha)
        // y después se borra el nodo del sucesor.
        if (teniaDosHijos)
        {
            Nodo padreSucesor = actual;
            Nodo sucesor = actual.Der;
            while (sucesor.Izq != null)
            {
                padreSucesor = sucesor;
                sucesor = sucesor.Izq;
            }
            actual.Clave = sucesor.Clave;
            actual.Valor = sucesor.Valor;
            padre = padreSucesor;
            actual = sucesor;
        }

        // CASOS 1 y 2: hoja (hijo = null) o un solo hijo
        Nodo hijo;

        if (actual.Izq != null)
        {
            hijo = actual.Izq;
        }
        else
        {
            hijo = actual.Der;
        }
        if (padre == null) raiz = hijo;
        else if (padre.Izq == actual) padre.Izq = hijo;
        else padre.Der = hijo;

        cantidad--;

        if (teniaDosHijos)
        {
            return ResultadoBorrado.DosHijos;
        }
        else if (hijo == null)
        {
            return ResultadoBorrado.Hoja;
        }
        else
        {
            return ResultadoBorrado.UnHijo;
        }
    }

    public void Vaciar()
    {
        raiz = null;
        cantidad = 0;
    }

    // Izquierda, raíz, derecha -> salen ordenados
    public void RecorrerInOrden(Action<TValor> visitar)
    {
        Nodo[] pila = new Nodo[cantidad];
        int tope = 0;
        Nodo actual = raiz;

        while (actual != null || tope > 0)
        {
            while (actual != null)
            {
                pila[tope++] = actual;
                actual = actual.Izq;
            }
            actual = pila[--tope];
            visitar(actual.Valor);
            actual = actual.Der;
        }
    }

    // Raíz, izquierda, derecha
    public void RecorrerPreOrden(Action<TValor> visitar)
    {
        if (raiz == null) return;

        Nodo[] pila = new Nodo[cantidad];
        int tope = 0;
        pila[tope++] = raiz;

        while (tope > 0)
        {
            Nodo n = pila[--tope];
            visitar(n.Valor);
            if (n.Der != null) pila[tope++] = n.Der;
            if (n.Izq != null) pila[tope++] = n.Izq;
        }
    }

    // Izquierda, derecha, raíz
    public void RecorrerPostOrden(Action<TValor> visitar)
    {
        Nodo[] nodos = NodosEnPostOrden();
        for (int i = 0; i < nodos.Length; i++) visitar(nodos[i].Valor);
    }

    // Solo los valores con clave entre min y max (incluidos)
    public void RecorrerRango(TClave min, TClave max, Action<TValor> visitar)
    {
        Nodo[] pila = new Nodo[cantidad];
        int tope = 0;
        Nodo actual = raiz;

        while (actual != null || tope > 0)
        {
            while (actual != null)
            {
                if (actual.Clave.CompareTo(min) < 0) actual = actual.Der;
                else
                {
                    pila[tope++] = actual;
                    actual = actual.Izq;
                }
            }
            if (tope == 0) break;
            actual = pila[--tope];
            if (actual.Clave.CompareTo(max) > 0) break;
            visitar(actual.Valor);
            actual = actual.Der;
        }
    }

    // Árbol vacío = 0, solo la raíz = 1
    public int Altura()
    {
        Medir(out int altura);
        return altura;
    }

    // Equilibrado: en cada nodo las dos ramas difieren como mucho en 1
    public bool EstaEquilibrado()
    {
        return Medir(out _);
    }

    // En post-orden los hijos se miden siempre antes que su padre
    private bool Medir(out int alturaTotal)
    {
        bool equilibrado = true;
        Nodo[] nodos = NodosEnPostOrden();

        for (int i = 0; i < nodos.Length; i++)
        {
            Nodo n = nodos[i];
            int izq;
            int der;

            if (n.Izq == null)
            {
                izq = 0;
            }
            else
            {
                izq = n.Izq.Altura;
            }

            if (n.Der == null)
            {
                der = 0;
            }
            else
            {
                der = n.Der.Altura;
            }
            n.Altura = 1 + Math.Max(izq, der);
            if (Math.Abs(izq - der) > 1) equilibrado = false;
        }

        if (raiz == null)
        {
            alturaTotal = 0;
        }
        else
        {
            alturaTotal = raiz.Altura;
        }
        return equilibrado;
    }

    private Nodo[] NodosEnPostOrden()
    {
        Nodo[] resultado = new Nodo[cantidad];
        if (raiz == null) return resultado;

        Nodo[] pila = new Nodo[cantidad];
        int tope = 0;
        int posicion = cantidad - 1; // se rellena de atrás hacia delante
        pila[tope++] = raiz;

        while (tope > 0)
        {
            Nodo n = pila[--tope];
            resultado[posicion--] = n;
            if (n.Izq != null)
            {
                pila[tope] = n.Izq;
                tope++;
            }

            if (n.Der != null)
            {
                pila[tope] = n.Der;
                tope++;
            }
        }
        return resultado;
    }

    // Texto con la forma del árbol (I = hijo izquierdo, D = derecho)
    public string Dibujar()
    {
        if (raiz == null) return "(árbol vacío)";

        StringBuilder texto = new StringBuilder();
        Nodo[] pila = new Nodo[cantidad];
        int[] niveles = new int[cantidad];
        string[] lados = new string[cantidad];
        int tope = 0;
        pila[tope] = raiz; niveles[tope] = 0; lados[tope] = "Raíz"; tope++;

        while (tope > 0)
        {
            tope--;
            Nodo n = pila[tope];
            int nivel = niveles[tope];
            texto.Append(' ', nivel * 4).Append(lados[tope]).Append(": ").Append(n.Valor).AppendLine();

            if (n.Der != null) { pila[tope] = n.Der; niveles[tope] = nivel + 1; lados[tope] = "D"; tope++; }
            if (n.Izq != null) { pila[tope] = n.Izq; niveles[tope] = nivel + 1; lados[tope] = "I"; tope++; }
        }
        return texto.ToString();
    }
}
