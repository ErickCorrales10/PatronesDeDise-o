// #include "../../header.h"
#include <iostream>
#include <string>
#include  "../../ProductosAbstractos/habilidad.h"

using namespace std;

string RayoEnergia::NombreHabilidad()
{
    return "Rayo Energia";
}

int RayoEnergia::Poder()
{
    return 60;
}

string RayoEnergia::Descripcion()
{
    return "Un ataque magico que lanza un rayo de energia"
    " hacia el enemigo, con la posibilidad de aturdirlo.";
}
