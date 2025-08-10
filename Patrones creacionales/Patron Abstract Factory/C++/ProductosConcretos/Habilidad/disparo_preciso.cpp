// #include "../../header.h"
#include <iostream>
#include <string>
#include  "../../ProductosAbstractos/habilidad.h"

using namespace std;

string DisparoPreciso::NombreHabilidad()
{
    return "Disparo Preciso";
}

int DisparoPreciso::Poder()
{
    return 70;
}

string DisparoPreciso::Descripcion()
{
    return "Un tiro bien apuntado que aumenta la "
    "probabilidad de hacer un golpe critico.";
}
