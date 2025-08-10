// #include "../header.h"
#include <iostream>
#include <string>
#include "../interface_fabrica_personajes.h"
#include "../ProductosAbstractos/arma.h"
#include "../ProductosAbstractos/armadura.h"
#include "../ProductosAbstractos/habilidad.h"

using namespace std;


Arma* FabricaPersonajeFuturista::CrearArma() 
{
    return new ArmaLaser();
}
Armadura* FabricaPersonajeFuturista::CrearArmadura() 
{
    return new ArmaduraDiamante();
}
Habilidad* FabricaPersonajeFuturista::CrearHabilidad()
{
    return new DisparoPreciso();
}