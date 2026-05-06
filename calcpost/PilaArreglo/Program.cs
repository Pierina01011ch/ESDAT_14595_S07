// crear una calculadora post fija
//debe pedirse al usuario que ingrese un numero o un signo de operacion: +, -, *, /
//si es un numero se agrega a la pila
//si es una operacion, se quitan los 2 ultimo numneros de la pila,
//se les opera y el resultado se devuelve a la pila. Ese resultado se mostrara en pantalla

using PilaArreglo;

PilaAr pila = new PilaAr();
string entrada;

Console.WriteLine("=====Calculadora Postfija=====");
Console.WriteLine("Ingrese números u operadores (+ - * /)");
Console.WriteLine("Escriba 'salir' para terminar\n");

while (true)
{
    Console.Write(">> ");
    entrada = Console.ReadLine();

    if (entrada.ToLower() == "salir")
        break;
    double numero;

    if (double.TryParse(entrada, out numero))
        pila.Push(numero);
    else if (entrada == "+" || entrada == "-" || entrada == "*" || entrada == "/")
    {
        if (pila.Count() < 2)
        {
            Console.WriteLine("Error: Insuficientes números");
            continue;
        }
        double a, b;

        if (!pila.Pop(out b) || !pila.Pop(out a))
        {
            Console.WriteLine("Error en la pila");
            continue;
        }
        double res = 0;

        switch (entrada)
        {
            case "+":
                res = a + b;
                break;
            case "-":
                res = a - b;
                break;
            case "*":
                res = a * b;
                break;
            case "/":
                if (b == 0)
                {
                    Console.WriteLine("Error división por cero");
                    pila.Push(a);
                    pila.Push(b);
                    continue;
                }
                res = a / b;
                break;
        }
        pila.Push(res);
        Console.WriteLine("Resultado: " + res);
    }
    else Console.WriteLine("Entrada inválida");
}
Console.WriteLine("Calculadora terminada");
