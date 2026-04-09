# Calculadoradelegados

En esta práctica se creo una calculadora en consola que permite realizar operaciones matemáticas basicas (sumar, restar, multiplicar y dividir) utilizando delegados en C#

El objetivo de esta practica es aplicar el uso de delegados en C# para ejecutar operaciones matemáticas dinamicamente sin depender de estructuras condicionales tradicionales

# Que son los delegados?

Un delegado  es un tipo de variable que almacena la referencia a un metodo, es decir, que permite guardar un metodo dentro de una variable y ejecutarlo más adelante.

# Porque usar delegados en vez de llamar metodos?

Usar delegados permite que el programa decida que metodo ejecutar mientras esta funcionando.

En la calculadora en vez de llamar un método diferente en cada caso lo que se hace es guardar el metodo en el delegado según la opcion que elige el usuario. Despues, el delegado ejecuta ese metodo.

Esto hace que el programa sea más ordenado, más fácil de entender y que se puedan agregar nuevas operaciones sin tener que cambiar mucho el código principal.

# Como se implementaron en el proyecto?

1. Se creó la clase operaciones donde se definió el delegado.

2. Se implementaron los métodos:
sumar
restar
multiplicar
dividir

3. En Program.cs, el usuario selecciona la operación.

4. Dependiendo de la opción, se asigna el método correspondiente al delegado.

5. El delegado ejecuta la operación con los números ingresados por el usuario.

# Ejemplo de entrada y salida

Entrada:
Opción: 1
Primer número: 5
Segundo número: 3

Salida:
El resultado de la suma es 8

# Capturas

En este caso el usuario sumo 2 numeros
<img width="1919" height="1001" alt="Captura de pantalla 2026-04-09 193254" src="https://github.com/user-attachments/assets/148540e5-ed2a-4276-a700-ea643ea780ec" />

En este caso el usuario resto 2 numeros
<img width="1919" height="999" alt="Captura de pantalla 2026-04-09 193309" src="https://github.com/user-attachments/assets/2158ed2e-7ed3-4533-b952-f4679e73fe72" />

En este caso multiplico 2 numeros
<img width="1919" height="1006" alt="Captura de pantalla 2026-04-09 193323" src="https://github.com/user-attachments/assets/b3ce4e9f-eb78-4f59-b536-4d4fecd52c06" />

En este caso dividio 2 numeros
<img width="1919" height="1010" alt="Captura de pantalla 2026-04-09 193343" src="https://github.com/user-attachments/assets/d4f72889-15aa-45b4-a550-b848c53838a1" />



