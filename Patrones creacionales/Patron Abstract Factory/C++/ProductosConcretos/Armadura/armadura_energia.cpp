// #include "../../header.h"
#include <iostream>
#include <string>
#include "../../ProductosAbstractos/armadura.h"

using namespace std;

string ArmaduraEnergia::NombreArmadura()
{
    return "Armadura de energia";
}

int ArmaduraEnergia::Defensa()
{
    return 30;
}

int ArmaduraEnergia::Durabilidad()
{
    return 150;
}
int ArmaduraEnergia::NivelRequerido()
{
    return 5;
}

string ArmaduraEnergia::Descripcion()
{
    return "Un campo de energia que protege al portador de ataques magicos"
    " y fisicos. Ideal para personajes con habilidades magicas, esta armadura se adapta a los ataques.";
}