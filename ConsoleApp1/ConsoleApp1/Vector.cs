using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace tarea
{
    class Perro
    {
        
        
        private string _nombre;
        private int _edad;
        private string _raza;

            
        public void setNombre(string nombre)
        {
           _nombre = nombre;
        }
        public void setEdad(int edad)
        {
            _edad = edad;
        }

        public void setRaza(string raza)
        {
            _raza = raza;
        }


        public string getNombre()
        {
            return _nombre;
        }

        public int getEdad()
        {
            return _edad;
        }

        public string getRaza()
        {
            return _raza;
        }

        public void Ladrar()
        {
            Console.WriteLine("Guau");
        }

        public void Llamar()
        {
            Console.WriteLine($"El perro se llama {_nombre} y es de raza {_raza} y la edad {_edad}");
        }

    }
}
  

