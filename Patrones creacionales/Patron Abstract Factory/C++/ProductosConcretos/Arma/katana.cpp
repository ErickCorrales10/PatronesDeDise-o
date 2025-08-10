// #include "../../header.h"
#include <iostream>
#include <string>
#include "../../ProductosAbstractos/arma.h"

using namespace std;

string Katana::NombreArma() 
{
    return "Katana";
}

int Katana::DanioArma()
{
    return 20;
}

string Katana::HabilidadArma()
{
    return "Corte - Una tecnica que permite al portador desenvainar la katana y atacar en un solo movimiento rapido.";
}

string Katana::Descripcion()
{
    return "Una espada japonesa de hoja curva, conocida por su afilado corte y su disenio elegante. "
    "La katana es ideal para guerreros que valoran la velocidad y la precision, "
    "permitiendo ataques rapidos y letales.";
}
