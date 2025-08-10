// #include "../header.h"
#include <iostream>
#include <string>
#include "../interface_fabrica_personajes.h"
#include "../ProductosAbstractos/arma.h"
#include "../ProductosAbstractos/armadura.h"
#include "../ProductosAbstractos/habilidad.h"

Arma* FabricaPersonajeModerno::CrearArma()
{
    return new ArmaDeFuego();
}
Armadura* FabricaPersonajeModerno::CrearArmadura() 
{
    return new ArmaduraEnergia();
}
Habilidad* FabricaPersonajeModerno::CrearHabilidad()
{
    return new RayoEnergia();
}
