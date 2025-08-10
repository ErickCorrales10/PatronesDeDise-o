using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace PatronComposite
{
    public class Archivo : Componente
    {
        private int _tamanio;

        public Archivo(string nombre, int tamanio) : base(nombre)
        {
            _tamanio = tamanio;
        }

        public int Tamanio { get { return _tamanio; }}

        public override void AgregarHijo(Componente c) => Console.WriteLine("Nada");

        public override IList<Componente> ObtenerHijos()
        {
            return null;
        }

        public override int ObtenerTamanio
        {
            get
            {
                return _tamanio;
            }
        }
    }
}