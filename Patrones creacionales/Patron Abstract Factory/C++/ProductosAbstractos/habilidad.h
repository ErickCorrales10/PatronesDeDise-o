#ifndef HABILIDAD_H
#define HABILIDAD_H

#include <iostream>
#include <string>

// #include "../header.h"

using namespace std;

class Habilidad 
{
    public:
        virtual string NombreHabilidad() = 0;

        virtual int Poder() = 0;

        virtual string Descripcion() = 0;

        virtual ~Habilidad() = default;

};

class CuracionRapida : public Habilidad
{
    public:
        string NombreHabilidad() override;
        int Poder() override;
        string Descripcion() override;
};

class DisparoPreciso : public Habilidad
{
    public:
        string NombreHabilidad() override;
        int Poder() override;
        string Descripcion() override;
};

class RayoEnergia : public Habilidad
{
    public:
        string NombreHabilidad() override;
        int Poder() override;
        string Descripcion() override;
};

#endif // HABILIDAD_H