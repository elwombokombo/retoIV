# API Test Guisos

Proyecto de pruebas automatizadas desarrollado con **pytest** utilizando dos APIs públicas.

## APIs

- TheMealDB
- Open-Meteo

## Casos de prueba

### TheMealDB

- Búsqueda de 5 guisos.
- Validación de código 200.
- Validación de contenido.
- Validación de esquema JSON.
- ID inexistente.
- Búsqueda inexistente.

### Open-Meteo

- Consulta del clima actual.
- Validación de temperatura.
- Coordenadas inválidas.

### Integración

Se consulta una receta en TheMealDB y posteriormente la temperatura actual en Montevideo mediante Open-Meteo.

Regla de negocio:

> Si la temperatura es menor a **15°C**, el guiso queda oficialmente justificado.

## Instalación

```bash
pip install -r requirements.txt
```

## Ejecutar

```bash
pytest
```

## Reporte HTML

```bash
pytest --html=reports/Veredicto_Gastronomico_Oficial.html --self-contained-html
```