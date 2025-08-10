// #include "../../header.h"
#include <iostream>
#include <string>
#include "../../ProductosAbstractos/armadura.h"

using namespace std;

string ArmaduraDiamante::NombreArmadura()
{
    return "Armadura de diamante";
}

int ArmaduraDiamante::Defensa()
{
    return 50;
}

int ArmaduraDiamante::Durabilidad() 
{
    return 200;
}

int ArmaduraDiamante::NivelRequerido()
{
    return 10;
}

string ArmaduraDiamante::Descripcion()
{
    return "Una armadura forjada a partir de diamantes pulidos, "
    "que brilla intensamente y refleja la luz. Ofrece una defensa excepcional contra ataques fisicos"
    " y magicos, convirtiendola en una de las mejores armaduras del juego. Su resistencia y durabilidad"
    " son insuperables, lo que la convierte en la eleccion perfecta para los guerreros mas poderosos que"
    " buscan la maxima protección sin comprometer su estilo.";
}
