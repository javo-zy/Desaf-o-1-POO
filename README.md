# Desafío Práctico 1 - POO104

Sistema de gestión de clientes de un banco, desarrollado en **C# con Windows Forms**.

## Datos del proyecto

| | |
|---|---|
| **Asignatura** | POO104 – Programación Orientada a Objetos |
| **Universidad** | Universidad Don Bosco |
| **Grupo** | 04L |
| **Ciclo** | 02 2026 |
| **Docente** | Mario Meléndez |

## Descripción

El programa permite almacenar y administrar los datos de los clientes de un banco mediante el uso de clases:

- Nombre
- Dirección
- Teléfono
- Correo electrónico
- Saldo (monto)
- Número de cuenta

## Funcionalidades

- **Mostrar clientes**: lista todos los clientes registrados en una tabla.
- **Registrar nuevo cliente**: formulario con validación de campos (correo válido, número de cuenta no repetido, saldo inicial ≥ 0).
- **Realizar depósitos**: se selecciona un cliente y se le abona un monto a su cuenta.
  - Si el depósito es **mayor a $500.00**, se otorga un **bono de $0.10 por cada $10.00** depositados, el cual se suma automáticamente al saldo.
- **Ver estado de cuenta**: muestra toda la información asociada a un cliente en particular.

## Estructura del proyecto
