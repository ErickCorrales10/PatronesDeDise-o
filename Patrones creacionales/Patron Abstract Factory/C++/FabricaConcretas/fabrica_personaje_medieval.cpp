#include <iostream>
#include <string>
#include "../interface_fabrica_personajes.h"
#include "../ProductosAbstractos/arma.h"
#include "../ProductosAbstractos/armadura.h"
#include "../ProductosAbstractos/habilidad.h"


Arma* FabricaPersonajeMedieval::CrearArma()
{
    return new Katana();
}
Armadura* FabricaPersonajeMedieval::CrearArmadura()
{
    return new ArmaduraMetal();
}
Habilidad* FabricaPersonajeMedieval::CrearHabilidad()
{
    return new CuracionRapida();
}
