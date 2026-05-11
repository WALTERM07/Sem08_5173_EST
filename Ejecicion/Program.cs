using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Clases;

namespace Ejecicion
{
    public class Program
    {
        static void Main(string[] args)
        {
            Persona p1 = new Persona();
            p1.nombre = "Juan";
            p1.apellidos = "Perez";
            p1.edad = 19;
            p1.prioridad =false;


            Persona p2 = new Persona();
            p2.nombre = "Luis";
            p2.apellidos = "Quiroz";
            p2.edad = 19;
            p2.prioridad = false;

            Persona p3 = new Persona();
            p3.nombre = "Valery";
            p3.apellidos = "Poma";
            p3.edad = 19;
            p3.prioridad = false;

            Persona p4 = new Persona();
            p4.nombre = "Mateo";
            p4.apellidos = "Ramos";
            p4.edad = 19;
            p4.prioridad = false;

            Persona p5 = new Persona();
            p5.nombre = "Paolo";
            p5.apellidos = "Castillo";
            p5.edad = 19;
            p5.prioridad = true;

            Persona p6 = new Persona();
            p6.nombre = "Lucho";
            p6.apellidos = "Sánchez";
            p6.edad = 19;
            p6.prioridad = false;

            Persona p7 = new Persona();
            p7.nombre = "Jean";
            p7.apellidos = "Messias";
            p7.edad = 19;
            p7.prioridad = true;



            ColaPrioridad cp=new ColaPrioridad();
            Console.WriteLine("Elemento por Encolar..");
            cp.Encolar(p1);
            cp.Mostrar();
            Console.ReadKey();

           
            Console.WriteLine("Elemento por Encolar..");
            cp.Encolar(p2);
            cp.Mostrar();
            Console.ReadKey();

          
            Console.WriteLine("Elemento por Encolar..");
            cp.Encolar(p3);
            cp.Mostrar();
            Console.ReadKey();

           
            Console.WriteLine("Elemento por Encolar..");
            cp.Encolar(p4);
            cp.Mostrar();
            Console.ReadKey();

            Console.WriteLine("Elemento por Encolar..");
            cp.Encolar(p5);
            cp.Mostrar();
            Console.ReadKey();

         
            Console.WriteLine("Elemento por Encolar..");
            cp.Encolar(p6);
            cp.Mostrar();
            Console.ReadKey();

            Console.WriteLine("Elemento por Encolar..");
            cp.Encolar(p7);
            cp.Mostrar();
            Console.ReadKey();
        }
    }
}
