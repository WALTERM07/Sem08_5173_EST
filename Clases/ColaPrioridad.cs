using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Clases
{
    public class ColaPrioridad
    {
        public Nodo frente = null;
        public Nodo final = null;
        public void Encolar(Persona p) 
        {
            Nodo nuevo = new Nodo();
            nuevo.dato = p;
            if (frente == null)
            {
                frente = nuevo;
                final = nuevo;
            }
            else
            {
                if (p.prioridad)
                {
                    //codigo con prioridad 
                    if (frente.dato.prioridad)
                    {
                        //si el dato del frente tiene prioridad
                        nuevo.sig = frente;
                        frente = nuevo;
                    }
                    else 
                    {
                        //sabiendo que la cola si tiene elementos 
                        //con prioridad
                        Nodo temp = frente;
                        while (temp.sig.dato.prioridad)
                        {
                            //tem.sig (siguiente Nodo, la que esta al costado).dato(la informacion de esse nodo).prioridad(cual es el tipo de prioridad)
                            temp = temp.sig;
                            //cuando el siguiente no tenga prioridad sale con el ultimo dato que tenia prioridad
                        }
                        nuevo.sig= temp.sig;//muestra el nodo, recordando el ultimo dato con prioridad que leyo 
                        //temp.sig(el siguiente nodo, que ya no tiene prioridad)
                    }
                }
                else
                {
                    final.sig = nuevo;
                    final=nuevo;
                }
            }
        }
        public Persona Desencolar()
        {
            Persona p = null;
            if (frente != null)
            {
                p = frente .dato;
                frente = frente.sig;
            }
            return p;
        }
        
        public void Mostrar()
        {
            Console.WriteLine(":::::::::::Frente:::::::::::");
            Nodo temp = frente;
            while (temp!=null)
            {
                Console.WriteLine(temp.dato);
                temp = temp.sig;
            }
            Console.WriteLine(":::::::::::Final:::::::::::::");
        }
    }
}
