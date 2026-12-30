using System;

// Ordena por precio y, si coincide, por ID (así no hay claves repetidas)
public readonly struct ClavePrecio : IComparable<ClavePrecio>
{
    public readonly int Precio;
    public readonly int Id;

    public ClavePrecio(int precio, int id)
    {
        Precio = precio;
        Id = id;
    }

    public int CompareTo(ClavePrecio otra)
    {
        int cmp = Precio.CompareTo(otra.Precio);
        if (cmp != 0)
        {
            return cmp;
        }
        else
        {
            return Id.CompareTo(otra.Id);
        }
    }
}
