#ifndef ARMADURA_H
#define ARMADURA_H

// #include "../header.h"
#include <iostream>
#include <string>

using namespace std;


class Armadura 
{
    public:
        virtual string NombreArmadura() = 0;

        virtual int Defensa() = 0;

        virtual int Durabilidad() = 0;

        virtual int NivelRequerido() = 0;

        virtual string Descripcion() = 0;

        virtual ~Armadura() = default;
};

class ArmaduraDiamante : public Armadura
{
    public:
        string NombreArmadura() override;
        int Defensa() override;
        int Durabilidad() override;
        int NivelRequerido() override;
        string Descripcion() override;
};

class ArmaduraMetal : public Armadura
{
    public:
        string NombreArmadura() override;
        int Defensa() override;
        int Durabilidad() override;
        int NivelRequerido() override;
        string Descripcion() override;
};

class ArmaduraEnergia : public Armadura
{
    public:
        string NombreArmadura() override;
        int Defensa() override;
        int Durabilidad() override;
        int NivelRequerido() override;
        string Descripcion() override;
};

#endif // ARMADURA_H