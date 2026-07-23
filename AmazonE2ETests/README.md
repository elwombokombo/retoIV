# Pruebas E2E - Operación Frazadita ❄️

## Descripción

Proyecto de pruebas End-To-End utilizando:

- .NET SDK
- SpecFlow
- Gherkin
- Playwright
- NUnit

Las pruebas automatizan flujos de usuario utilizando BDD y el patrón Page Object Model (POM).


## Requisitos

Antes de ejecutar el proyecto se debe tener instalado:

- .NET SDK
- Navegadores compatibles con Playwright


## Instalación

Clonar el repositorio y ubicarse en la carpeta del proyecto:

```bash
cd AmazonE2ETests
```

Restaurar las dependencias:

```bash
dotnet restore
```


Instalar los navegadores de Playwright:

```bash
pwsh bin/Debug/net10.0/playwright.ps1 install
```


## Ejecución de pruebas

Para ejecutar todos los escenarios automatizados:

```bash
dotnet test
```


El comando:

- Compila el proyecto.
- Ejecuta los escenarios definidos en los archivos Feature.
- Inicia Playwright.
- Ejecuta las validaciones con NUnit.
- Muestra el resultado de las pruebas.


## Estructura del proyecto

```
AmazonE2ETests

│
├── Features
│   └── Archivos .feature con escenarios Gherkin
│
├── Pasos
│   └── Implementación de los pasos en C#
│
├── Páginas
│   └── Clases Page Object Model
│
├── Hooks
│   └── Configuración de navegador y ciclo de vida de pruebas
│
└── AmazonE2ETests.csproj
```


## Flujo de ejecución

```
Feature (.feature)
        ↓
SpecFlow
        ↓
Clases de Pasos
        ↓
Page Object Model
        ↓
Playwright
        ↓
NUnit
        ↓
Resultado de prueba
```


## Resultado esperado

Al finalizar la ejecución se mostrará en consola:

- Cantidad de pruebas ejecutadas.
- Pruebas exitosas.
- Pruebas fallidas.
- Errores encontrados.


Ejemplo:

```
Test Run Successful

Total tests: 2
Passed: 2
Failed: 0
```