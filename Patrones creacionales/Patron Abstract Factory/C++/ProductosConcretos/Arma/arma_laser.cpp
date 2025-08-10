// #include "../../header.h"
#include <iostream>
#include <string>
#include "../../ProductosAbstractos/arma.h"

using namespace std;

string ArmaLaser::NombreArma()
{
    return "Pistola Laser";
}

int ArmaLaser::DanioArma()
{
    return 40;
}

string ArmaLaser::HabilidadArma()
{
    return "Charged Shot - Permite cargar un disparo que inflige el doble de danio.";
}

string ArmaLaser::Descripcion()
{
    return "Un arma futurista que dispara rayos laser. Ofrece alta precision y danio,"
    " ideal para guerreros que luchan a distancia.";
}
