// #include "../../header.h"
#include <iostream>
#include <string>
#include "../../ProductosAbstractos/armadura.h"

using namespace std;

string ArmaduraMetal::NombreArmadura()
{
    return "Armadura de metal";
}

int ArmaduraMetal::Defensa()
{
    return 15;
}

int ArmaduraMetal::Durabilidad()
{
    return 100;
}

int ArmaduraMetal::NivelRequerido()
{
    return 2;
}

string ArmaduraMetal::Descripcion()
{
    return "Una armadura pesada hecha de placas metalicas. Ofrece "
    "la mejor proteccion contra ataques fisicos, ideal para guerreros de primera linea. ";
}
