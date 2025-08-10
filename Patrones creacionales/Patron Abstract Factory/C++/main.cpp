#include "header.h"
#include <iostream>
#include <string>
#include <conio.h>

using namespace std;

int main() {
    system("cls");
    cout << "\n\t\tCreando un personaje Moderno...\n" << endl;
    IFabricaPersonaje* fabricaModerna = new FabricaPersonajeModerno();
    CrearPersonaje personajeModerno = CrearPersonaje(fabricaModerna);
    personajeModerno.MostrarPersonaje();
    getch();

    system("cls");
    cout << "\n\t\tCreando un personaje Medieval...\n" << endl;
    IFabricaPersonaje* fabricaMedieval = new FabricaPersonajeMedieval();
    CrearPersonaje personajeMedieval = CrearPersonaje(fabricaMedieval);
    personajeMedieval.MostrarPersonaje();
    getch();
    
    system("cls");
    cout << "\n\t\tCreando un personaje Futurista...\n" << endl;
    IFabricaPersonaje* fabricaFuturista = new FabricaPersonajeFuturista();
    CrearPersonaje personajeFuturista = CrearPersonaje(fabricaFuturista);
    personajeFuturista.MostrarPersonaje();
}
