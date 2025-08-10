// #include "../../header.h"
#include <iostream>
#include <string>
#include "../../ProductosAbstractos/arma.h"

using namespace std;

string ArmaDeFuego::NombreArma() 
{
    return "ShotGun";
}

int ArmaDeFuego::DanioArma()
{
    return 30;
}

string ArmaDeFuego::HabilidadArma()
{
    return "Blast - Dispara una salva que inflige danio a todos los enemigos en un area cercana.";
}

string ArmaDeFuego::Descripcion()
{
    return "Un arma de fuego de corto alcance que dispara multiples proyectiles."
    " Efectiva en combates cercanos, causando danio masivo a varios enemigos.";
}