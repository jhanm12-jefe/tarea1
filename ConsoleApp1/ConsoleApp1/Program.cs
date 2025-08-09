using System;

namespace tarea 
{
    public class Program 
    {
        static void Main() 
        {
            Perro miPerro = new Perro();
            miPerro.setNombre("Firulais");
            miPerro.setEdad(3);
            miPerro.setRaza("Labrador");

            miPerro.Ladrar();
            miPerro.Llamar();
            Console.WriteLine($"Edad del perro: {miPerro.getEdad()} años");

            
            Mesa miMesa = new Mesa();
            miMesa.setPatas(4);
            miMesa.setMarca("Muebles CUMBRE");
            miMesa.setColor("Marrón");

            miMesa.Sentarse();
            Console.WriteLine($"La mesa tiene {miMesa.getPatas()} patas");

           
        }
    }
}