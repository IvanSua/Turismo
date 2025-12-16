# Modulo Web Ordenes de Ingreso Turismo - Centro Recreativo

Sistema web desarrollado en ASP.NET Web Forms con VB.NET y SQL Server para la gestion de ordenes de ingreso del Centro Recreativo.

## Estructura del Proyecto

```
Turismo/
├── Database/                    # Scripts SQL
│   ├── 01_CreateDatabase.sql   # Creacion de base de datos
│   ├── 02_CreateTables.sql     # Creacion de tablas
│   ├── 03_InsertInitialData.sql # Datos iniciales
│   └── 04_StoredProcedures.sql # Stored procedures
├── TurismoWeb/                  # Proyecto ASP.NET
│   ├── App_Code/               # Clases de acceso a datos
│   │   ├── DatabaseHelper.vb   # Helper de conexion
│   │   ├── AfiliadosDAL.vb     # Acceso a datos de afiliados
│   │   ├── CatalogosDAL.vb     # Acceso a catalogos
│   │   ├── TransaccionesDAL.vb # Acceso a transacciones
│   │   └── ReportesDAL.vb      # Acceso a reportes
│   ├── Pages/                  # Paginas del sistema
│   │   ├── Transacciones.aspx  # Registro de transacciones
│   │   ├── Reportes.aspx       # Listado de transacciones
│   │   ├── ABMTarifas.aspx     # ABM de tarifas
│   │   ├── ABMMediosPago.aspx  # ABM de medios de pago
│   │   └── ABMMotivos.aspx     # ABM de motivos
│   ├── css/                    # Estilos CSS
│   ├── js/                     # JavaScript
│   ├── Default.aspx            # Pagina principal
│   ├── Web.config              # Configuracion
│   └── TurismoWeb.vbproj       # Archivo de proyecto
└── TurismoWeb.sln              # Archivo de solucion
```

## Requisitos

- Microsoft .NET Framework 4.8
- SQL Server 2016 o superior
- IIS 7.5 o superior (para produccion)
- Visual Studio 2019/2022 (para desarrollo)

## Instalacion

### 1. Base de Datos

Ejecutar los scripts SQL en el siguiente orden:

1. `01_CreateDatabase.sql` - Crea la base de datos `TurismoCentroRecreativo`
2. `02_CreateTables.sql` - Crea las tablas del sistema
3. `03_InsertInitialData.sql` - Inserta datos iniciales (tipos de tarjeta, motivos, medios de pago, tarifas de ejemplo)
4. `04_StoredProcedures.sql` - Crea los stored procedures

### 2. Configuracion de Conexion

Editar el archivo `TurismoWeb/Web.config` y modificar las cadenas de conexion:

```xml
<connectionStrings>
    <add name="TurismoConnection"
         connectionString="Data Source=SERVIDOR;Initial Catalog=TurismoCentroRecreativo;User ID=usuario;Password=password;MultipleActiveResultSets=True"
         providerName="System.Data.SqlClient"/>

    <add name="AfiliadosConnection"
         connectionString="Data Source=SERVIDOR;Initial Catalog=AFILIADOS;User ID=usuario;Password=password;MultipleActiveResultSets=True"
         providerName="System.Data.SqlClient"/>
</connectionStrings>
```

### 3. Despliegue

1. Abrir la solucion `TurismoWeb.sln` en Visual Studio
2. Compilar el proyecto (Build > Build Solution)
3. Publicar en IIS o ejecutar localmente con IIS Express

## Funcionalidades

### Registro de Transacciones
- Busqueda de afiliados por DNI o numero de afiliado
- Indica si el afiliado esta de baja
- Permite agregar invitados (hasta 3 por afiliado) o externos
- Seleccion de motivo de pago mediante checkbox
- Seleccion de medio de pago (Efectivo o Debito)
- Para pagos con debito: seleccion de tarjeta (Visa, Maestro, Cabal) y numero de cupon obligatorio
- Campo de observaciones opcional

### Reportes
- Listado diario de transacciones con filtro por fechas
- Muestra: Nro. de transaccion, Nombre y apellido, Motivo, Medio de pago, Importe, Nro. cupon
- Subtotales por medio de pago
- Total general
- Exportar a PDF/HTML para impresion

### Administracion (ABM)
- **Tarifas**: Alta, baja y modificacion de tarifas por motivo con vigencia
- **Medios de Pago**: Alta, baja y modificacion de medios de pago
- **Motivos**: Alta, baja y modificacion de motivos de pago

## Tablas de la Base de Datos

- `Tipo_Tarjeta`: Tipos de tarjeta de debito (Visa, Maestro, Cabal)
- `Tipo_Persona`: Tipos de persona (Afiliado, Invitado, Externo)
- `Motivo`: Motivos de pago
- `Medio_Pago`: Medios de pago disponibles
- `Tarifas`: Tarifas por motivo con fechas de vigencia
- `Externos`: Registro de personas externas e invitados
- `Transacciones`: Tabla principal de transacciones
- `Contador_Transacciones`: Secuencia para numeros de transaccion

## Integracion con Sistema de Afiliados

El sistema se conecta a la base de datos `AFILIADOS` (tabla `Afil_Samaeafi`) para buscar datos de afiliados. La consulta debe adaptarse a la estructura real de esa tabla.

## Configuracion Adicional

En `Web.config > appSettings`:

```xml
<add key="MaxInvitadosPorAfiliado" value="3"/>
<add key="NombreEmpresa" value="Centro Recreativo"/>
```

## Notas de Desarrollo

- Las bajas de registros son logicas (campo `activo`)
- Las fechas se manejan en formato dd/MM/yyyy para la interfaz
- Los montos se formatean en pesos argentinos ($)
- El sistema soporta multiples lineas por transaccion (un afiliado + varios invitados/externos)
