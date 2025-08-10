namespace PatronObserver
{
    class Program
    {
        static void Main(string[] args)
        {
            // Crea el sujeto que notifica cambios
            Subject _subject = new Subject();

            // Crea el primer observador
            IObserver _observer1 = new ConcreteObserver("Observador 1");
            // Crea el segundo observador
            IObserver _observer2 = new ConcreteObserver("Observador 2");

            // Registra el primer observador
            _subject.Attach(_observer1);
            // Registra el segundo observador
            _subject.Attach(_observer2);

            // Cambia el estado del sujeto y notifica a los observadores
            _subject.ChangeState("Estado 1");
            // Cambia el estado del sujeto y notifica a los observadores
            _subject.ChangeState("Estado 2");

            Console.ReadKey();
            

        }
    }
}
