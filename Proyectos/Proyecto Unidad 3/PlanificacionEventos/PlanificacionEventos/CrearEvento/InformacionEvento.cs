using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanificacionEventos
{
    public class InformacionEvento
    {
        // Propiedades que representan diferentes aspectos de un evento
        public string TipoEvento { get; set; }
        public string NumeroInvitados { get; set; }
        public string Lugar { get; set; }
        public string TemaEvento { get; set; }
        public string HoraInicio { get; set; }
        public string HoraTerminacion { get; set; }
        public string Organizador { get; set; }
        public string NombreCliente { get; set; }
        public string TelefonoCliente { get; set; }
        public string DireccionCliente { get; set; }
        public string EmailCliente { get; set; }
        public string FechaEvento { get; set; }
        public List<Producto> Comida { get; set; }
        public List<Producto> Postres { get; set; }
        public List<Producto> Bebida { get; set; }
        public string NumeroMeseros { get; set; }

        // Constructor completo que inicializa todas las propiedades del evento
        public InformacionEvento(string tipoEvento, string numeroInvitados,
            string lugar, string temaEvento, string horaInicio, string horaTerminacion,
            string organizador, string nombreCliente, string telefonoCliente, string direccionCliente,
            string emailCliente, string fechaEvento, List<Producto> comida, List<Producto> postres,
            List<Producto> bebida, string numeroMeseros)
        {
            TipoEvento = tipoEvento;
            NumeroInvitados = numeroInvitados;
            Lugar = lugar;
            TemaEvento = temaEvento;
            HoraInicio = horaInicio;
            HoraTerminacion = horaTerminacion;
            Organizador = organizador;
            NombreCliente = nombreCliente;
            TelefonoCliente = telefonoCliente;
            DireccionCliente = direccionCliente;
            EmailCliente = emailCliente;
            FechaEvento = fechaEvento;
            Comida = comida;
            Postres = postres;
            Bebida = bebida;
            NumeroMeseros = numeroMeseros;
        }

        // Constructor alternativo que inicializa las propiedades sin la parte de productos ni meseros
        public InformacionEvento(string tipoEvento, string numeroInvitados,
            string lugar, string temaEvento, string horaInicio, string horaTerminacion,
            string organizador, string nombreCliente, string telefonoCliente, string direccionCliente,
            string emailCliente, string fechaEvento)
        {
            TipoEvento = tipoEvento;
            NumeroInvitados = numeroInvitados;
            Lugar = lugar;
            TemaEvento = temaEvento;
            HoraInicio = horaInicio;
            HoraTerminacion = horaTerminacion;
            Organizador = organizador;
            NombreCliente = nombreCliente;
            TelefonoCliente = telefonoCliente;
            DireccionCliente = direccionCliente;
            EmailCliente = emailCliente;
            FechaEvento = fechaEvento;

        }
    }


}
