// #include "../../header.h"
#include <iostream>
#include <string>
#include  "../../ProductosAbstractos/habilidad.h"

using namespace std;

string CuracionRapida::NombreHabilidad()
{
    return "Curacion Rapida";
}

int CuracionRapida::Poder() 
{
    return 50;
}

string CuracionRapida::Descripcion()
{
    return "Una habilidad que permite al jugador "
    "recuperar salud rapidamente.";
}
