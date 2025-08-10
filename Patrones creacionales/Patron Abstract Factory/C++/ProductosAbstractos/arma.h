#ifndef ARMA_H
#define ARMA_H

// #include "../header.h"
#include <iostream>
#include <string>

using namespace std;

class Arma 
{
    public:
        virtual string NombreArma() = 0;

        virtual int DanioArma() = 0;

        virtual string HabilidadArma() = 0;

        virtual string Descripcion() = 0;

        virtual ~Arma() = default;
};

class Katana: public Arma
{
    public:
        string NombreArma() override;
        int DanioArma() override;
        string HabilidadArma() override;
        string Descripcion() override;
};

class ArmaDeFuego : public Arma
{
    public:
        string NombreArma() override;
        int DanioArma() override;
        string HabilidadArma() override;
        string Descripcion() override;
};

class ArmaLaser : public Arma
{
    public:
        string NombreArma() override;
        int DanioArma() override;
        string HabilidadArma() override;
        string Descripcion() override;
};

#endif // ARMA_H