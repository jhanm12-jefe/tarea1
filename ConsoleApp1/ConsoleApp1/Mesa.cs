using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace tarea
{
    class Mesa
    {
        private int _patas;
        private string _marca;
        private string _color;

        
        public void setPatas(int patas)
        {
            _patas = patas;
        }

        public void setMarca(string marca)
        {
            _marca = marca;
        }

        public void setColor(string color)
        {
            _color = color;
        }

        public int getPatas()
        {
            return _patas;
        }

        public string getMarca()
        {
            return _marca;
        }
        public string getColor()
        {
            return _color;
        }

        public void Sentarse()
        {
            Console.WriteLine($"Te sentaste en una silla color {_color}");
        }
    }
}
