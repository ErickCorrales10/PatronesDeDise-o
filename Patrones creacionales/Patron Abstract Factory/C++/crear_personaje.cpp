
#include "header.h"

void CrearPersonaje::MostrarPersonaje()
{
    cout << "\n\t\tArma\n\n" 
        << "Nombre del arma: " << arma->NombreArma() << "\n"
        << "Danio causado: " << arma->DanioArma() << "\n"
        << "Habilidad del arma: " << arma->HabilidadArma() << "\n"
        << "Descripcion del arma: " << arma->Descripcion() << "\n";

    cout << "\n\t\tArmadura\n\n" 
        << "Nombre de la armadura: " << armadura->NombreArmadura() << "\n"
        << "Defensa de la armadura: " << armadura->Defensa() << "\n"
        << "Durabilidad de la armadura: " << armadura->Durabilidad() << "\n"
        << "Nivel requerido para obtener la armadura: " << armadura->NivelRequerido() << "\n"
        << "Descripcion de la armadura: " << armadura->Descripcion() << "\n";

    cout << "\n\t\tHabilidad\n\n" 
        << "Nombre de su habilidad: " << habilidad->NombreHabilidad() << "\n"
        << "Poder de danio: " << habilidad->Poder() << "\n"
        << "Descripcion de la habilidad: " << habilidad->Descripcion() << "\n";
}