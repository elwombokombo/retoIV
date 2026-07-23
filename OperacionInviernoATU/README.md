# ❄️ Operativo Invierno ATU
## Pruebas de Performance Climáticas con NBomber

Sistema de pruebas de rendimiento desarrollado para simular la demanda de consultas climáticas de la **Asociación de Tortafriteros del Uruguay (ATU)** durante jornadas de frío y lluvia.

El objetivo es evaluar cómo responde el sistema ante múltiples consultas simultáneas provenientes de distintas ciudades del Uruguay.

---

# 📌 Descripción

El proyecto realiza pruebas de carga sobre un servicio climático simulado utilizando **NBomber**, generando tráfico concurrente y recopilando métricas de rendimiento.

Durante la ejecución se analizan:

- Cantidad total de solicitudes.
- Solicitudes exitosas y fallidas.
- Tiempo promedio de respuesta.
- Percentil 95 (P95).
- Distribución de consultas por ciudad.
- Evolución de latencia.
- Dashboard visual con gráficos.

---

# 🛠️ Tecnologías utilizadas

- .NET 10
- C#
- NBomber 6.3.0
- HTML5
- CSS
- JavaScript
- Chart.js

---

# 📂 Estructura del proyecto

```
OperacionInviernoATU/

│
├── Program.cs
│
├── Servicios/
│   └── Servicios relacionados al clima
│
├── Modelos/
│   └── Modelos utilizados durante las pruebas
│
├── Reportes/
│   └── dashboard.html
│
├── reports/
│   └── Reportes generados por NBomber
│
├── OperativoInviernoATU.csproj
│
└── README.md
```

---

# ⚙️ Requisitos previos

Antes de ejecutar el proyecto es necesario tener instalado:

## .NET SDK

Verificar instalación:

```bash
dotnet --version
```

Se recomienda:

```
.NET 10 SDK
```

---

# 🚀 Instalación

Clonar el repositorio:

```bash
git clone <URL_DEL_REPOSITORIO>
```

Ingresar al proyecto:

```bash
cd OperacionInviernoATU
```

Restaurar dependencias:

```bash
dotnet restore
```

---

# ▶️ Ejecución

Para compilar:

```bash
dotnet build
```

Para ejecutar las pruebas:

```bash
dotnet run
```

Durante la ejecución NBomber iniciará la simulación de carga.

Ejemplo:

```
Scenario: Consulta clima ATU

Requests:
2400

Successful:
1489

Failed:
911
```

---

# 📊 Dashboard de resultados

Al finalizar la prueba se genera automáticamente:

```
Reportes/dashboard.html
```

Abrirlo con un navegador:

```powershell
start .\Reportes\dashboard.html
```

El dashboard muestra:

## Métricas generales

- Total Requests
- Solicitudes exitosas
- Solicitudes fallidas
- Latencia promedio
- P95

## Gráficos

### Consultas por ciudad

Permite visualizar la distribución de tráfico generado entre ciudades.

### Resultado de solicitudes

Comparación entre:

- Solicitudes exitosas.
- Solicitudes fallidas.

### Evolución de latencia

Muestra el comportamiento del tiempo de respuesta durante la prueba.

---

# 🧪 Configuración de la prueba

La simulación utiliza un modelo de carga:

```
Usuarios simulados:
100

Intervalo:
5 segundos

Duración:
2 minutos
```

Esto representa un escenario de alta demanda durante eventos climáticos adversos.

---

# 📈 Métricas principales

## Latencia

Tiempo que tarda el sistema en responder una solicitud.

Valores importantes:

- Media: tiempo promedio.
- P95: tiempo máximo esperado para el 95% de las solicitudes.

---

## Requests por segundo (RPS)

Cantidad de solicitudes procesadas por segundo.

Permite evaluar la capacidad del sistema bajo carga.

---

# ⚠️ Advertencias conocidas

Durante la restauración pueden aparecer advertencias relacionadas con:

```
MessagePack 2.5.192
```

Estas corresponden a vulnerabilidades conocidas del paquete utilizado por una dependencia.

No impiden la ejecución del proyecto.

---

# 🧹 Limpieza del proyecto

Para limpiar archivos generados:

```bash
dotnet clean
```

También pueden eliminarse manualmente:

```
bin/
obj/
reports/
Reportes/dashboard.html
```

Luego regenerar:

```bash
dotnet build
dotnet run
```

---

# ✅ Resultado esperado

Al completar correctamente la ejecución se obtiene:

✔ Prueba de carga ejecutada con NBomber  
✔ Métricas de rendimiento generadas  
✔ Reportes automáticos  
✔ Dashboard visual interactivo  
✔ Análisis de comportamiento bajo presión  

---

# 👨‍💻 Autor

Proyecto desarrollado para pruebas de performance:

**Operativo Invierno ATU**