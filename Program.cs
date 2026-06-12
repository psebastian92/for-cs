// ── EJERCICIO 1: Barra de carga ──────────────────────
Console.WriteLine("Cargando...");
Console.WriteLine();

for (int i = 0; i <= 100; i++)
{
    Console.WriteLine(i + "%");
    Thread.Sleep(50);
}

Console.WriteLine("¡Listo!");

// ── EJEMPLO 2: Promedio de notas ───────────────────
Console.WriteLine("\nIngresá cuántas notas querés promediar: ");
int cantidad = int.Parse(Console.ReadLine());

int suma = 0;

for (int i = 0; i < cantidad; i++)
{
    Console.Write("Nota " + (i + 1) + ": ");
    int nota = int.Parse(Console.ReadLine());
    suma += nota;
}

double promedio = (double) suma / cantidad;
Console.WriteLine("\nEl promedio es: " + promedio);