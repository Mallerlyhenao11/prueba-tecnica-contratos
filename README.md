# API REST – Gestión de Contratos (.NET 6)

Este proyecto implementa una API REST construida en **.NET 6** que permite gestionar contratos mediante los endpoints GET y POST.  
Incluye validaciones, DTOs, manejo de excepciones y un repositorio en memoria para simular el acceso a datos.

---

# 🟩 Parte 1 – SQL ORACLE

### 📌 Consulta solicitada

```sql
SELECT 
    DEPENDENCIA,
    TIPO,
    SUM(VALOR) AS TOTAL_GASTADO
FROM GASTOS
WHERE FECHA >= ADD_MONTHS(TRUNC(SYSDATE), -12)
GROUP BY DEPENDENCIA, TIPO
ORDER BY TOTAL_GASTADO DESC;
```

### 📌 Índice recomendado

```sql
CREATE INDEX IDX_GASTOS_FECHA_DEP_TIPO 
ON GASTOS (FECHA, DEPENDENCIA, TIPO);
```

### 📌 Justificación  
El índice inicia por **FECHA**, mejorando el filtro del último año.  
Incluir **DEPENDENCIA** y **TIPO** optimiza el `GROUP BY`.  
Reduce lectura de bloques y mejora el rendimiento de la consulta.

---

# 🟦 Parte 2 – API REST en .NET 6

## 🚀 Tecnologías utilizadas

- **.NET 6 (LTS)**
- **ASP.NET Core Web API**
- **C# 10**
- **Swagger / OpenAPI**
- **AutoMapper**
- **InMemory Repository (simulación de base de datos)**

---

## 📦 Dependencias necesarias

Instaladas automáticamente por NuGet:

- `AutoMapper`  
- `AutoMapper.Extensions.Microsoft.DependencyInjection`  
- `Swashbuckle.AspNetCore`  
- `Microsoft.AspNetCore.OpenApi` (incluido por defecto)  

> No se necesita una base de datos real; se usa un repositorio en memoria como solicita la prueba técnica.

---

## ▶️ Instrucciones para correr la API

### **1️⃣ Verificar versión de .NET instalada**

```bash
dotnet --version
```

---

### **2️⃣ Ejecutar el proyecto**

#### ✔ Opción A – Visual Studio
1. Abrir la solución  
2. Seleccionar **Debug**  
3. Presionar **F5**

#### ✔ Opción B – Consola

```bash
dotnet run
```

---

### **3️⃣ Abrir Swagger UI**

En el navegador:

```
https://localhost:{puerto}/swagger
```

Desde allí podrás:

- Ejecutar **GET /api/contratos**
- Ejecutar **POST /api/contratos**
- Ver validaciones
- Ver manejo de errores del middleware global

---

# 🟧 Validaciones aplicadas (Parte 2)

✔ Vigencia entre **2020 y 2025**  
✔ Entidad no vacía  
✔ FechaFin >= FechaInicio  
✔ Valor mayor que cero  
✔ Simulación de error en BD si Entidad = `"ERROR_DB"`  
✔ Middleware global captura y formatea errores

---

# 🟪 Preguntas adicionales (Parte 2)

## ✔ 1. Diferencias entre SOAP y REST

1. SOAP usa XML obligatorio; REST usa JSON, XML o texto.  
2. SOAP es un protocolo estricto; REST es un estilo arquitectónico.  
3. SOAP soporta múltiples protocolos; REST solo HTTP/HTTPS.  
4. SOAP es más pesado (XML enorme); REST es liviano y rápido.  
5. SOAP usa WS-Security; REST usa HTTPS, tokens o JWT.

---

## ✔ 2. Flujo completo de un mensaje SOAP

1. El cliente construye un **SOAP Envelope**.  
2. El mensaje viaja por HTTP/S o transporte soportado.  
3. El servidor valida esquema, encabezados y WS-Security.  
4. Procesa la operación del Body.  
5. Retorna un **SOAP Response**.  
6. El cliente deserializa la respuesta.

---

## ✔ 3. Seguridad SOAP + ejemplo UsernameToken

SOAP utiliza **WS-Security**, que incluye:

- UsernameToken  
- Firmas digitales  
- Timestamps  
- Encriptación  
- Tokens SAML  

**Ejemplo UsernameToken:**

```xml
<soap:Header>
  <wsse:Security>
    <wsse:UsernameToken>
      <wsse:Username>usuarioPrueba</wsse:Username>
      <wsse:Password Type="wsse:PasswordText">User123</wsse:Password>
      <wsu:Created>2025-01-10T10:00:00Z</wsu:Created>
    </wsse:UsernameToken>
  </wsse:Security>
</soap:Header>
```

---

# 🟦 Parte 3 – Documento arquitectónico (archivo aparte)

El documento **Parte3_Integracion.pdf** incluye:

- Flujo de integración entre sistemas  
- Validaciones previas a ejecución de pago  
- Trazabilidad y auditoría  
- Diagrama


---

