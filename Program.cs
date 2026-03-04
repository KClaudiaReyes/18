using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _18
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Dictionary <int , string> usuarios = new Dictionary<int , string>();
            int opcion = 0;
            do
            {
                Console.WriteLine("***** MENU ******");
                Console.WriteLine(" 1. ingresar ");
                Console.WriteLine(" 2.mostrar ");
                Console.WriteLine(" 0. SAlir ");
                Console.WriteLine("eliga una opcion ");
                opcion = int.Parse(Console.ReadLine());
                Console.Write(opcion);
                

                switch(opcion)
                {
                  case 1:  Console.WriteLine(" 1. ingresar ");

                        Console.WriteLine("ingrese ID: ");
                        int cod = int.Parse(Console.ReadLine());
                        if (usuarios.ContainsKey(cod))
                        {
                            Console.WriteLine(" ERROR: el ID" + cod + " ya existe");

                        }
                        else
                        {
                            Console.WriteLine("ingrese el nombre: ");
                             string nombre = Console.ReadLine();
                            usuarios.Add(cod, nombre);
                            Console.WriteLine(" usuario agregado exitosamente");
                        }

                        break;
                        case 2: Console.WriteLine(" 2.mostrar ");
                        if (usuarios.Count > 0)
                        {
                            foreach( var item in usuarios)
                            {
                                Console.WriteLine(item.Key + item.Value);
                            }
                        }
                        else
                        {
                            Console.WriteLine(" no hay usuarios, esta vacio ");
                        }
                        break;
                        case 3: Console.WriteLine(" SALIENDO....");
                        break;
                        case 4:
                    default:  Console.WriteLine(" opcion invalida");
                        break;

                }






            } while (opcion!=0);


        }
    }
}
