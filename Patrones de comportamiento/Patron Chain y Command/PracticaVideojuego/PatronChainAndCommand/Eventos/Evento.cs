namespace PatronChainAndCommand
{
    // Clase abstracta que representa un evento en la cadena
    public abstract class Evento
    {
        protected Evento? siguienteEvento; // Referencia al siguiente evento en la cadena

        // Establece el siguiente evento de la cadena
        public void EstablecerSiguiente(Evento siguiente) => siguienteEvento = siguiente;

        // Método para procesar el evento
        public abstract void Procesar(int puntos);
    }
}