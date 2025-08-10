using System;
using System.Collections.Generic;
using System.Reflection.Metadata.Ecma335;

namespace PatronComposite
{
    public class Directorio : Componente
    {
        private List<Componente> _hijos;

        public Directorio(string nombre) : base(nombre) // Instanciamos la lista hijos para poderla manipular
        {
            _hijos = new List<Componente>();
        }

        public override void AgregarHijo(Componente c) => _hijos.Add(c);
        public override IList<Componente> ObtenerHijos() => _hijos.ToArray();

        // Crear una variable 0 y acumula a todos los hijos, después consulta
        // a todos los hijos y suma para mostrar un total
        public override int ObtenerTamanio
        {
            get
            {
                int t = 0;
                foreach (var item in _hijos)
                    t += item.ObtenerTamanio;
            
                return t;
            }
        } 
    }
}