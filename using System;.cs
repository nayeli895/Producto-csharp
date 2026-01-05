using System;

// Clase Producto
public class Producto
{
    // Atributos privados
    private string codigo;
    private string descripcion;
    private double precio;

    // Propiedades públicas con get y set
    public string Codigo
    {
        get { return codigo; }
        set { codigo = value; }
    }

    public string Descripcion
    {
        get { return descripcion; }
        set { descripcion = value; }
    }

    public double Precio
    {
        get { return precio; }
        set { precio = value; }
    }

    // Constructor opcional (puedes omitirlo si no lo necesitas)
    public Producto(string codigo, string descripcion, double precio)
    {
        this.codigo = codigo;
        this.descripcion = descripcion;
        this.precio = precio;
    }

    // Constructor por defecto
    public Producto()
    {
    }

    // Método ToString opcional para facilitar la impresión
    public override string ToString()
    {
        return $"Código: {codigo}, Descripción: {descripcion}, Precio: {precio:C}";
    }
}

// Clase de prueba (el "conductor")
public class Program
{
    public static void Main(string[] args)
    {
        // Crear una instancia de Producto usando el constructor por defecto
        Producto producto1 = new Producto();
        producto1.Codigo = "P001";
        producto1.Descripcion = "Laptop Gamer";
        producto1.Precio = 1250.99;

        // Crear otra instancia usando el constructor con parámetros
        Producto producto2 = new Producto("P002", "Mouse Inalámbrico", 25.50);

        // Mostrar los productos
        Console.WriteLine(producto1);
        Console.WriteLine(producto2);
    }
}