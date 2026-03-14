using System;
using System.Text.RegularExpressions;

public class Validar
{
    private const string PatronNombre = @"^[a-zA-ZÑñÁáÉéÍíÓóÚú\s]+$";
    private const string PatronCurp = @"^[A-ZÑ][AEIOUX][A-Z]{2}[0-9]{2}"+
                                      "(0[1-9]|1[0-2])(0[1-9]|[12][0-9]|3[01])[HM]"+
                                      "(AS|BC|BS|CC|CL|CM|CS|CH|DF|DG|GT|GR|HG|JC|"+
                                      "MC|MN|MS|NT|NL|OC|PL|QT|QR|SP|SL|SR|TC|TS|TL|VZ|YN|ZS|NE)"+
                                      "[B-DF-HJ-NP-TV-ZÑ]{3}[A-Z0-9][0-9]$";
    private const string PatronRfc = @"^[A-ZÑ][AEIOUX][A-Z]{2}[0-9]{2}"+
                                     "(0[1-9]|1[0-2])(0[1-9]|[12][0-9]|3[01])"+
                                     @"([A-Z\d]{3})";
    private const string PatronCorreo = @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9._%+-]+\.[a-zA-Z]{2,}$";

    public static bool ValidarNombre(string nombre) => Regex.IsMatch(nombre, PatronNombre);
    public static bool ValidarCurp(string curp) => Regex.IsMatch(curp, PatronCurp);
    public static bool ValidarRfc(string rfc) => Regex.IsMatch(rfc, PatronRfc);
    public static bool ValidarCorreo(string correo) => Regex.IsMatch(correo, PatronCorreo);
}

class Program
{
    static void Main()
    {
        string cadena_aux;
        bool ciclo;
        do
        {
            do
            {

                Console.Clear();
                Console.WriteLine("*** Elmer Bandian Gonzalez Haas - 23470134 - Lenguajes y Autómatas ***");
                Console.WriteLine("***********  Bienvenido al autómata  ***********");
                Console.WriteLine("***********  Reglas del juego: Introduzca un identificador (Curp, rfc, Nombre o email)  ***********\n" +
                                  "***********  El programa lo evaluará y decidirá el tipo de documento introducido  ***********\n" +
                                  "***********  Por favor, introduzca el identificador: ");
                ciclo = false;
                string cadena = Console.ReadLine();
                if (Validar.ValidarNombre(cadena) == true) Console.WriteLine("El identificador es un nombre!");
                else if (Validar.ValidarCurp(cadena) == true) Console.WriteLine("El identificador es una CURP!");
                else if (Validar.ValidarRfc(cadena) == true) Console.WriteLine("El identificador es un RFC!");
                else if (Validar.ValidarCorreo(cadena) == true) Console.WriteLine("El identificador es un correo electrónico!");
                else
                {
                    Console.WriteLine("El identificador ingresado no es valido, intenta de nuevo");
                    Console.ReadKey();
                    ciclo = true;
                }
            } while (ciclo);
            do
            {
                Console.WriteLine("Quieres jugar de nuevo? Y/N");
                cadena_aux = Console.ReadLine();
                if (cadena_aux == "Y" || cadena_aux == "y") ciclo = true;
                else if (cadena_aux == "N" || cadena_aux == "n") {
                    Console.Clear();
                    Console.WriteLine("********************* Gracias por jugar *********************\n");
                    ciclo = false; } ;
            } while ((cadena_aux!="Y" && cadena_aux!="y"&&cadena_aux!="N"&&cadena_aux!="n"));
        } while (ciclo);
    }
}
