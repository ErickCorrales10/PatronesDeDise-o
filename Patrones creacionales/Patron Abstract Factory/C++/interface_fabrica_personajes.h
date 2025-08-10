#ifndef IFABRICAPERSONAJE_H
#define IFABRICAPERSONAJE_H

// #include "header.h"
#include <iostream>
#include <string>
#include "ProductosAbstractos/arma.h"
#include "ProductosAbstractos/armadura.h"
#include "ProductosAbstractos/habilidad.h"

using namespace std;

class IFabricaPersonaje
{
    public:
        virtual Arma* CrearArma() = 0;
        virtual Armadura* CrearArmadura() = 0;
        virtual Habilidad* CrearHabilidad() = 0;
};

class FabricaPersonajeFuturista : public IFabricaPersonaje
{
    public:
        Arma* CrearArma() override;
        Armadura* CrearArmadura() override;
        Habilidad* CrearHabilidad() override;
        
};

class FabricaPersonajeMedieval : public IFabricaPersonaje
{
    public:
        Arma* CrearArma() override;
        Armadura* CrearArmadura() override;
        Habilidad* CrearHabilidad() override;
};

class FabricaPersonajeModerno : public IFabricaPersonaje
{
    public:
        Arma* CrearArma() override;
        Armadura* CrearArmadura() override;
        Habilidad* CrearHabilidad() override;
};

#endif // IFABRICAPERSONAJE_H