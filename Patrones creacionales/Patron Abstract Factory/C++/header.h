#ifndef HEADER_H
#define HEADER_H

#include <iostream>
#include <string>

#include "interface_fabrica_personajes.h"

using namespace std;

class CrearPersonaje
{
    private:
        Arma* arma;
        Armadura* armadura;
        Habilidad* habilidad;
    public:
        CrearPersonaje(IFabricaPersonaje* fabrica)
        {
            arma = fabrica->CrearArma();
            armadura = fabrica->CrearArmadura();
            habilidad = fabrica->CrearHabilidad();
        }

        void MostrarPersonaje();
        ~CrearPersonaje()
        {
            delete arma;
            delete armadura;
            delete habilidad;
        }
};

#endif