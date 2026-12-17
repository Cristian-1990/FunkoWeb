# FunkoApp

![.NET](https://img.shields.io/badge/.NET-10-512BD4?style=flat-square&logo=dotnet&logoColor=white)
![C#](https://img.shields.io/badge/C%23-14-239120?style=flat-square&logo=csharp&logoColor=white)
![Razor Pages](https://img.shields.io/badge/Razor%20Pages-ASP.NET%20Core-512BD4?style=flat-square)
![Tests](https://img.shields.io/badge/tests-145%20passing-2ea44f?style=flat-square)
![SQLite](https://img.shields.io/badge/EF%20Core-SQLite-003B57?style=flat-square&logo=sqlite&logoColor=white)

Práctica de la unidad 3 de Desarrollo Web en Entorno Servidor (DWES): desarrollo de páginas web dinámicas en .NET.

Es una tienda de Funkos (figuras de vinilo coleccionables) hecha con **Razor Pages**: un catálogo
que se puede buscar y filtrar por categoría, con alta, edición y eliminación de Funkos (solo para el administrador) y subida de su imagen, cuentas de usuario, carrito de la compra y contador de visitas por Funko.

**Autores:** Cristian Álvarez · Jesús Cobo

---

## 🎯 Qué hace

- **Catálogo** con todos los Funkos, su imagen, su categoría, su año y su precio con IVA.
- **Buscador por nombre** que no distingue mayúsculas.
- **Una página por categoría**, a la que se llega desde el menú. El menú sale de la base de datos: si se añade una categoría, aparece sola.
- **Crear, editar y eliminar** Funkos. Editar y eliminar tienen su propia página, que muestra los datos del Funko.
- **Imagen del Funko**, opcional. Si no se sube ninguna se usa una por defecto. Al editar con otra imagen se borra la anterior del disco, y al eliminar el Funko se borra también su fichero.
- **Ficha de cada Funko** (`/Detalle/{id}`) con un **contador de visitas** que vive en la sesión: cada navegador cuenta las suyas, y si borra la cookie o entra en incógnito, empieza otra vez en 1.
- **Cuentas con ASP.NET Core Identity**: Crear Cuenta, Login, Salir, **Mi Zona** (muestra el correo y el rol) y cambio de contraseña. Hay dos roles, `User` (el de quien se registra) y `Admin`.
- **Permisos:** solo el `Admin` puede crear, editar y eliminar Funkos; quien no lo sea ve la página de acceso denegado, y quien no haya entrado va al Login.
- **Carrito y compra:** cualquiera puede añadir Funkos y ver su carrito (se guarda en la sesión). Para **Comprar** hay que haber entrado; si no, se va al Login y, al entrar, se vuelve a la compra. La compra es de demostración: no cobra nada y vacía el carrito.
- **Localización en tres idiomas** (español, inglés y japonés): el menú tiene el selector, que guarda la elección en una cookie y te devuelve a la misma página. El menú, los textos del catálogo (portada, categorías, ficha y avisos) y el formato del precio cambian con el idioma; Login, Registro, Compra, Eliminar y los formularios siguen en español.
- **Caché y compresión:** la portada se guarda un minuto en la caché de salida y la lista de categorías cinco en memoria; crear, editar o eliminar un Funko vacía la portada al instante. Acerca de además le dice al navegador que la guarde un minuto (`[ResponseCache]`). Las respuestas salen comprimidas con GZIP. Qué se cachea y qué no, en «La caché» más abajo.
- **Docker:** una imagen por fases (`FunkoApp/Dockerfile`) que arranca con `docker run -p 8080:8080` y responde en la portada, con un `HEALTHCHECK` sobre `/health`. Además hay un `docker compose` con PostgreSQL y Redis como ampliación. Los pasos, en «Docker» más abajo.
- **Acerca de**, con la ficha de GitHub de los autores.
- Cabecera con la navegación y pie de página (2DAW · 2026) comunes a todas las páginas.

### Lo que pedía la pizarra, y dónde está

| Pizarra | Dónde está |
|---------|------------|
| Funko N — 1 Categoría | `Funko` y `Category`, relación configurada en `FunkoDbContext` |
| Navegación: Catálogo, categorías, Acerca de | `_Layout.cshtml` y el componente de vista `CategoryMenu` |
| Pinchar en una categoría muestra solo esa categoría | `Pages/Categoria.cshtml` (`/Categoria/{id}`) |
| Acerca de con la ficha de GitHub | `Pages/AcercaDe.cshtml` |
| Buscar filtra por nombre | `Pages/Index.cshtml` (`/?busqueda=`) |
| + Nuevo / Crear | `Pages/Crear.cshtml` |
| Imagen, o imagen por defecto | `FunkoMapper` y `wwwroot/images/funko-sin-imagen.svg` |
| Editar y Eliminar: página que muestra los datos | `Pages/Editar.cshtml` y `Pages/Eliminar.cshtml` |
| Editar con imagen actualiza y borra la vieja; eliminar borra | `EditarModel`, `EliminarModel` y `StorageService.DeleteFile` |
| ★ Limpiar en el formulario | Botón "Limpiar" de `Pages/Crear.cshtml` |
| Footer 2DAW 2026 | `_Layout.cshtml` |

Y la de la **pizarra del 3 de diciembre**, con lo que se añadió después:

| Pizarra | Dónde está |
|---------|------------|
| Autenticación y autorización: USER / ADMIN | `AppUser` (Identity) y los roles que crea `IdentitySeeder` |
| Nuevo, Actualizar y Borrar: solo visibles para Admin | `[Authorize(Roles = "Admin")]` en `Crear`, `Editar` y `Eliminar` |
| Crear Cuenta · Login · LogOut | `Pages/Account/Registro`, `Login` y `Salir` |
| Mi Zona: ver datos y cambiar contraseña | `Pages/Account/MiZona` y `CambiarClave` |
| Comprar → ver, pero si no está autenticado → Login | `Pages/Compra` con `[Authorize]`; el carrito (`Pages/Carrito`) es público |
| ★ Contador de visitas por Funko (apuntes del profesor, práctica 03 punto 10) | `Pages/Detalle` y la sesión |

Y la de la **pizarra del 9 de diciembre**, en lo que toca al rendimiento:

| Pizarra | Dónde está |
|---------|------------|
| Caché de respuesta: Output | `OutputCacheConfig` (políticas `Catalogo` y `PaginaPublica`), `Pages/Index` y `Pages/AcercaDe`; se vacía en `Crear`, `Editar` y `Eliminar` |
| Caché de respuesta: Response | `[ResponseCache]` en `Pages/AcercaDe` (`Cache-Control: private,max-age=60`) |
| Caché en memoria (apuntes 21.2.1) | `FunkoService.GetCategoriesAsync` con `IMemoryCache` |
| GZIP | `CompressionConfig` |
| Localización: español, inglés y un tercer idioma | `LocalizationConfig`, `SharedResource*.resx` (es, en y ja) y `Pages/Idioma` (el selector con cookie) |
| Playwright | `FunkoApp.Test/E2E`: Login, Comprar, Crear con imagen y Portada |
| Docker, en local | `FunkoApp/Dockerfile`, `.dockerignore`, `docker-compose.yml` y `docker-compose.dev.yml`; los pasos, en «Docker» |

---

## 🏗️ Arquitectura

Las páginas solo se ocupan de la presentación. El negocio, los datos y el almacenamiento viven en `FunkoApp.Shared`.

```mermaid
flowchart LR
    Navegador([Navegador]) --> Paginas["Razor Pages<br/>Index · Categoria · Detalle · Crear · Editar · Eliminar<br/>Carrito · Compra · Account/* · AcercaDe"]
    Paginas --> Servicio[IFunkoService]
    Paginas --> Carro[ICartService]
    Paginas --> Identidad["UserManager · SignInManager<br/>(Identity)"]
    Paginas --> Almacen[IStorageService]
    Carro --> Sesion[("Sesión<br/>(memoria del servidor)")]
    Paginas -.->|contador de visitas| Sesion
    Servicio --> Contexto[FunkoDbContext]
    Identidad --> Contexto
    Contexto --> BD[(SQLite)]
    Almacen --> Disco[("wwwroot/uploads/funkos")]
    Semilla["FunkoSeeder e IdentitySeeder"] -.->|solo en Development| Contexto
```

Una página nunca toca la base de datos ni el disco: pide al servicio y al almacén, y pinta lo que le devuelven. El carrito y el contador de visitas no están en la base de datos: viven en la sesión, que el navegador identifica con una cookie (`.AspNetCore.Session.FunkoApp`, `HttpOnly`) y caduca a los 20 minutos sin actividad.
El servicio devuelve DTOs, nunca la entidad, así que la vista no conoce el modelo de la base de datos.

### Modelo de datos

```mermaid
erDiagram
    CATEGORIA ||--o{ FUNKO : tiene
    CATEGORIA {
        long Id
        string Nombre
    }
    FUNKO {
        long Id
        string Nombre
        int Anio
        decimal PrecioReferencia
        string Imagen
        bool Activo
        bool EsNovedad
        long CategoriaId
    }
```

El nombre del Funko y el de la categoría son únicos. Una categoría con Funkos no se puede borrar.

Las cuentas las gestiona **ASP.NET Core Identity** en la misma base de datos: `FunkoDbContext` hereda de `IdentityDbContext<AppUser>`, así que además de estas dos tablas están las de usuarios y roles. La contraseña pide 4 caracteres como mínimo y un dígito, y el correo debe ser único.

### Qué pasa al editar un Funko con una imagen nueva

Es el flujo con más piezas. El orden importa: la imagen vieja solo se borra cuando los cambios ya están guardados.

```mermaid
sequenceDiagram
    actor U as Usuario
    participant P as EditarModel
    participant S as FunkoService
    participant A as StorageService
    U->>P: POST /Editar/3 (formulario + imagen nueva)
    P->>S: GetByIdAsync(3)
    S-->>P: Funko actual (con su imagen vieja)
    P->>A: SaveFileAsync(imagen nueva)
    A-->>P: ruta nueva (o el motivo del rechazo)
    P->>S: UpdateAsync(3, cambios con la ruta nueva)
    alt se guardó
        S-->>P: Funko actualizado
        P->>A: DeleteFile(imagen vieja)
        P-->>U: redirige a la portada con el aviso
    else nombre repetido o categoría inexistente
        S-->>P: null
        P->>A: DeleteFile(imagen nueva)
        P-->>U: vuelve al formulario con el error
    end
```

Si el almacén rechaza la imagen, no se llega a llamar al servicio. Si el servicio rechaza los cambios, la imagen recién subida se borra para no dejarla huérfana.

### Páginas y rutas

| Ruta | Página | Qué hace |
|------|--------|----------|
| `/` | `Index` | Catálogo y buscador (`?busqueda=`) |
| `/Categoria/{id}` | `Categoria` | Funkos de una categoría; 404 si no existe |
| `/Detalle/{id}` | `Detalle` | Ficha del Funko y su contador de visitas; si no existe, vuelve a la portada con un aviso |
| `/Crear` | `Crear` | Formulario de alta. **Solo Admin** |
| `/Editar/{id}` | `Editar` | Formulario precargado; el `id` va en la ruta. **Solo Admin** |
| `/Eliminar/{id}` | `Eliminar` | Muestra los datos y pide confirmar; el borrado es un POST. **Solo Admin** |
| `/Carrito` | `Carrito/Index` | Ver el carrito, añadir, quitar y vaciar. Público |
| `/Compra` | `Compra` | Resumen y confirmación de la compra. **Hay que haber entrado** |
| `/Account/Login` | `Account/Login` | Entrar; si venías de otra página, vuelve a ella |
| `/Account/Registro` | `Account/Registro` | Crear cuenta (rol `User`) y entrar |
| `/Account/Salir` | `Account/Salir` | Cerrar sesión (POST) |
| `/Account/MiZona` | `Account/MiZona` | Correo y rol del usuario. **Hay que haber entrado** |
| `/Account/CambiarClave` | `Account/CambiarClave` | Cambiar la contraseña. **Hay que haber entrado** |
| `/AcercaDe` | `AcercaDe` | Ficha de los autores |

Los formularios son `POST` con token antifalsificación, y siguen el patrón Post-Redirect-Get: tras un alta, una edición o un borrado correctos se redirige a la portada con el aviso en `TempData`.

---

## 📁 Estructura del proyecto

```
FunkoApp.slnx
├── FunkoApp/                       Razor Pages: lo que ve el usuario
│   ├── Pages/
│   │   ├── Index, Categoria, Detalle, Crear, Editar, Eliminar, Compra, AcercaDe, Idioma
│   │   ├── Account/                Login, Registro, Salir, MiZona, CambiarClave, AccessDenied
│   │   ├── Carrito/                Index
│   │   └── Shared/                 _Layout, _TarjetaFunko, _FormularioFunko y el componente CategoryMenu
│   ├── ViewComponents/             CategoryMenuViewComponent
│   ├── wwwroot/images/             imagen por defecto y las fotos de la semilla (images/funkos)
│   ├── wwwroot/uploads/            fotos que sube el usuario (uploads/funkos); no se versiona
│   ├── SharedResource*.resx        textos en español, inglés y japonés
│   ├── Dockerfile                  imagen por fases
│   └── Program.cs                  índice de llamadas: solo configura y arranca
├── FunkoApp.Shared/                Negocio, datos y almacenamiento
│   ├── Binders/                    DecimalModelBinder
│   ├── Data/                       FunkoDbContext (Fluent API) y las semillas (Funkos e Identity)
│   ├── Dtos/                       FunkoDto, CategoryDto
│   ├── Extension/                  Guardar y leer objetos en la sesión (SetJson, GetJson)
│   ├── Infrastructure/             Configuración de BD, servicios, MVC, sesión, localización, caché y compresión, e inicialización de la BD
│   ├── Mappers/                    entidad → DTO y formulario ↔ entidad
│   ├── Models/                     Funko, Category, AppUser y Cart/CartLine
│   ├── Services/                   IFunkoService y FunkoService
│   │   ├── Cart/                   ICartService y CartService (el carrito, en la sesión)
│   │   └── Storage/                IStorageService, StorageService y StorageResult
│   └── ViewModels/                 FunkoFormViewModel y el formulario de registro
├── FunkoApp.Test/                  Pruebas
│   ├── Binders/ Mappers/ Services/ Pages/
│   ├── Integration/                La aplicación real por HTTP
│   └── E2E/                        Playwright: un navegador real contra la aplicación arrancada
├── docker-compose.yml              PostgreSQL, Redis y la web (producción)
├── docker-compose.dev.yml          Solo la web, en Development
├── .dockerignore y .env.example    Lo que no entra en la imagen y la plantilla de la contraseña
└── docs/diseno.md                  Diseño en papel
```

---

## 📋 Requisitos

- SDK de **.NET 10**.
- No hace falta instalar nada más: la base de datos es un fichero SQLite que se crea solo.
- **Docker** solo si quieres arrancarla en contenedor (ver más abajo).

## ▶️ Cómo ejecutarlo

```powershell
dotnet run --project FunkoApp
```

Escucha en http://localhost:5147.

### Qué verás al arrancar

En **Development** la aplicación borra `funkos.db` y lo recrea en cada arranque, con tres categorías (Tenistas, Marvel y Dragon Ball) y 19 Funkos de ejemplo. Los años y precios de la semilla son inventados.
También crea los roles `Admin` y `User` y **una cuenta de administrador de desarrollo**, cuyo correo y clave están en las constantes de `IdentitySeeder` (`FunkoApp.Shared/Data/Seed`). Con ella se prueban Crear, Editar y Eliminar.
En cualquier otro entorno solo crea el esquema si no existe, crea los roles y no siembra nada más: **no hay cuenta de administrador**. La única excepción es el catálogo de ejemplo, que se siembra si la configuración `Database:Seed` vale `true` y la base está vacía.

---

## 🐳 Docker

El `FunkoApp/Dockerfile` es **por fases**:

- **`build`**: parte del SDK de .NET 10, restaura los paquetes y publica solo el proyecto `FunkoApp` (no los de pruebas).
- **`ejecucion`**: parte de la imagen `aspnet:10.0`, que solo trae el runtime, y copia lo publicado. Corre con un usuario sin privilegios (`appuser`), escucha en el puerto **8080** y lleva un `HEALTHCHECK` que pregunta a `/health`.

El `.dockerignore` deja fuera `bin`, `obj`, las pruebas, `.git`, el `.env`, las bases de datos locales y las imágenes subidas, para que nada de eso entre en la imagen.

### Construir y arrancar la imagen sola

Desde la raíz del repositorio:

```powershell
docker build -t funkoapp -f FunkoApp/Dockerfile .
```

```powershell
docker run -d --name funkoapp -p 8080:8080 -e "Database__Seed=true" funkoapp
```

Se comprueba con `curl` que responde en el puerto publicado, en la portada y en el sondeo de salud:

```powershell
curl.exe -s -o NUL -w "%{http_code}" http://localhost:8080/
```

```powershell
curl.exe http://localhost:8080/health
```

Un contenedor corre en **Production**, así que sigue las reglas de "cualquier otro entorno": crea el esquema y los roles, y **no hay administrador**. Sin `-e "Database__Seed=true"` el catálogo sale vacío. El doble guion bajo de `Database__Seed` es el `:` de las claves de configuración (`Database:Seed`). Para parar y borrar el contenedor: `docker rm -f funkoapp`.

### Con Docker Compose

**Producción** (`docker-compose.yml`): tres servicios, **PostgreSQL 17** (datos), **Redis 7** (sesión) y la web, publicada solo en `127.0.0.1:5104`. La contraseña de la base de datos no está en el repositorio: se lee del fichero `.env`, que git ignora. Hay una plantilla, `.env.example`:

```powershell
Copy-Item .env.example .env
```

Abre `.env` y cambia el valor de `POSTGRES_PASSWORD`. Después:

```powershell
docker compose up -d --build
```

Cuando `docker compose ps` muestre los tres servicios como `healthy`, la web está en http://localhost:5104 con el catálogo de ejemplo. Sin `.env`, Compose se niega a arrancar con el aviso `Falta POSTGRES_PASSWORD`. Para pararlo, `docker compose down`; con `-v` se borran también los datos (base de datos, sesiones, imágenes subidas y claves).

**Desarrollo** (`docker-compose.dev.yml`): solo la web, en Development y con SQLite, en http://localhost:5105. Aquí sí está la cuenta de administrador de desarrollo.

```powershell
docker compose -f docker-compose.dev.yml up -d --build
```

---

## ⚙️ Configuración

Todo está en `FunkoApp/appsettings.json`. En Docker se sobrescribe con variables de entorno, sin recompilar la imagen: el doble guion bajo `__` equivale a `:` (`Database__Provider` es `Database:Provider`).

```json
{
  "Storage": {
    "UploadPath": "uploads",
    "MaxFileSize": 5242880,
    "AllowedExtensions": [ ".jpg", ".jpeg", ".png", ".gif" ]
  }
}
```

| Clave | Para qué | Por defecto |
|-------|----------|-------------|
| `ConnectionStrings:DefaultConnection` | Cadena de conexión: fichero SQLite o servidor PostgreSQL, según `Database:Provider` | `Data Source=funkos.db` |
| `Database:Provider` | Base de datos: `Sqlite` o `Postgres` | `Sqlite` |
| `Database:Seed` | Fuera de Development, siembra el catálogo de ejemplo si la base está vacía | `false` |
| `Cache:Redis` | Dirección de Redis para guardar la sesión; si falta, la sesión vive en memoria | vacío |
| `Storage:UploadPath` | Carpeta de subidas, dentro de `wwwroot` | `uploads` |
| `Storage:MaxFileSize` | Tamaño máximo por imagen, en bytes | 5 MB |
| `Storage:AllowedExtensions` | Extensiones admitidas | jpg, jpeg, png, gif |

Hay **dos carpetas de imágenes, y no se mezclan**, como en los apuntes del profesor (`16-ficheros-almacenamiento.md`: lo que sirve el navegador y lo que guarda el servidor son mundos distintos):

- `wwwroot/uploads/funkos`: las fotos que sube el usuario. Las escribe y las borra `StorageService`. El `.gitignore` la excluye.
- `wwwroot/images/funkos`: las 16 fotos de la semilla, que son recursos de la aplicación y están en git. `StorageService.DeleteFile` solo borra dentro de la carpeta de subidas, así que **eliminar un Funko de la semilla no borra su foto**.

La imagen por defecto (`wwwroot/images/funko-sin-imagen.svg`) tampoco se puede borrar por esa vía.

---

## 🧠 Decisiones de diseño

Se marcan con ★ las que salen de nosotros y no del material del profesor.

### Solo Razor Pages

La práctica pide dos visiones (Razor Pages y MVC). Nos centramos en una: el proyecto se queda en lo que trata la unidad y se hace bien. Se eliminó el proyecto MVC que había al principio.

### El negocio vive aparte de las páginas

`FunkoApp.Shared` contiene el modelo, los datos y los servicios, como las soluciones del profesor. Las páginas solo piden datos y los pintan. Gracias a eso se pueden probar las páginas con un servicio simulado.

### El servicio devuelve DTOs y `null` o `bool`, no `Result`

Es lo que hace el profesor en esta unidad. Es una desviación consciente de la arquitectura con `Result<T, DomainError>` de `RepositorioRemoto`, que aquí sería maquinaria de más. `CreateAsync` y `UpdateAsync` devuelven `null` si no se puede guardar, y `DeleteAsync` devuelve `false` si no existía.

### ★ Un `null` cubre varios motivos

`CreateAsync` y `UpdateAsync` devuelven `null` tanto si el nombre ya existe como si la categoría no existe (o, al editar, si el Funko ya no existe). El profesor no tiene el caso de la categoría. El formulario solo ofrece categorías válidas, así que ese caso solo ocurre con una petición manipulada, y la página muestra un mensaje que cubre todos los motivos.

### La entidad, limpia; la validación, en el ViewModel

Las restricciones de la base de datos están en Fluent API, dentro de `FunkoDbContext`. La validación del formulario son atributos (`Required`, `StringLength`, `Range`) en `FunkoFormViewModel`. No usamos FluentValidation: el formulario no tiene reglas que crucen datos, y las únicas que sí (nombre repetido) las resuelve el servicio.

### El precio acepta coma o punto

El binder por defecto lee el número con la cultura del servidor: en uno en español, "15.50" se leería como 1550. `DecimalModelBinder` acepta "15,50" y "15.50" y siempre convierte con la cultura invariable. Se registra con `AddMvcOptions`, porque en Razor Pages no va en `RazorPagesOptions`.

Una forma como "1.299,00" se **rechaza** con un error en lugar de adivinar qué separador es el decimal. El comentario del binder del profesor dice que admite esa forma, pero su código también la rechaza; nosotros dejamos el comentario fiel al comportamiento y lo cubrimos con una prueba.

### Sin validación en el navegador

La validación se hace en el servidor. La de jQuery rechazaría "12,50" y se pelearía con el binder. Con JavaScript desactivado el comportamiento es el mismo.

### Eliminar es una página que enseña los datos

Es lo que dibuja la pizarra. El `GET` solo muestra el Funko y un botón de confirmar; el `POST` borra. No se usa un `confirm()` del navegador. El borrado es físico, no una baja lógica: la pizarra dice que al eliminar se borra el fichero, y eso solo tiene sentido si desaparece el registro.

### El identificador va en la ruta, no en el formulario

`/Editar/3` y `/Eliminar/3` usan el `id` de la ruta. Así un formulario manipulado no puede hacer que se edite o se borre otro Funko distinto del de la URL.

### Las imágenes

- **Copiado del profesor** (`04-ProductosFicheros`): `StorageService` y `StorageResult`. Comprueba, por este orden, que hay fichero, su tamaño, su extensión contra una lista blanca y su **firma real** (un `.exe` renombrado a `.png` se rechaza). El nombre en disco lo genera el servidor con una marca temporal y un trozo de guid; el nombre del cliente solo aporta la parte legible, ya saneada.
- **★ `DeleteFile`: el borrado del fichero es nuestro.** El código del profesor nunca borra el fichero viejo, pero la pizarra lo pide. Solo borra dentro de la carpeta de subidas: una ruta con `..`, una ruta absoluta o la imagen por defecto no se borran nunca. Los fallos del disco se capturan ahí, en el borde, y se traducen a `false`.
- **En la base de datos, `Imagen` es `null` si el Funko no tiene imagen propia.** El mapper la sustituye por la de por defecto al crear el DTO.
- **El orden importa:** la imagen vieja se borra después de guardar los cambios, y la nueva se borra si el guardado falla.
- Se sirve con `UseStaticFiles()`: `MapStaticAssets` solo conoce los ficheros que había al compilar, no los subidos en ejecución.

### ★ El menú de categorías es un componente de vista

La práctica pide un componente de vista para el "resumen del carrito". Como no hay carrito, lo sustituimos por el menú de categorías, que sale de la base de datos y por eso necesita un componente (el profesor usa un `foreach` sobre un enum en el layout, y a nosotros no nos vale).

### ★ La caché: qué se guarda y qué no

Sigue el patrón del profesor (apuntes del punto 21 y `soluciones/08-ProductosOptimizacion`). Hay tres piezas:

| Qué | Cómo | Cuánto | Quién lo vacía |
|-----|------|:------:|----------------|
| Portada (`/`) | Caché de salida, política `Catalogo`: una hoja por navegador (`Cookie`) y por idioma (`Accept-Language`) | 1 min | `Crear`, `Editar` y `Eliminar`, con la etiqueta `funkos` |
| Acerca de | Caché de salida, política `PaginaPublica`: una hoja por unidades del carrito y por cultura. Y `[ResponseCache]`: el navegador la guarda en privado | 1 min | Nadie hoy: la página es estática (etiqueta `paginas`). La copia del navegador no se puede vaciar |
| Lista de categorías | `IMemoryCache` dentro de `FunkoService` | 5 min | Caduca sola: la aplicación no crea categorías |

**Lo que no se cachea, y por qué** (apuntes 21.6): la ficha de cada Funko, porque su contador de visitas vive en la sesión y la hoja guardada lo congelaría; el carrito, Mi zona, la compra y las páginas de Crear, Editar y Eliminar, porque son datos de una persona o escrituras. Y **quien ha iniciado sesión nunca recibe una hoja de la caché de salida**: lo garantiza la política por defecto y lo comprueba una prueba de integración.

**Por qué una página con datos de la persona no puede usar la caché compartida tal cual.** La caché de salida guarda una respuesta y se la sirve a cualquiera (apuntes 21.2.4). Nuestra cabecera enseña el contador del carrito. Lo comprobamos con un `[OutputCache]` plano en Acerca de: el navegador B, con el carrito vacío, veía el «Carrito 1» del navegador A. Por eso las políticas varían la clave de la caché y la portada ni siquiera pinta el contador.

**Caché de salida contra `[ResponseCache]`.** La primera es el menú del día colgado en la puerta del bar: la guarda el servidor y la vaciamos nosotros con la etiqueta. La segunda es una nota que le pegas al cliente en la mano, «guárdate esto 60 segundos» (`Cache-Control: max-age=60`): la guarda su navegador y **el servidor no puede vaciarla**. Por eso solo la lleva Acerca de, que no cambia nunca, con tres cuidados:

- **`Location = Client`** (`private`), no `Any`: ningún proxy compartido guarda una hoja que lleva datos de una persona.
- **`VaryByHeader = "Cookie"`**: al iniciar o cerrar sesión la cookie cambia y el navegador pide una hoja nueva.
- **Sin contador del carrito en esa página** (`VistaCacheada`): el contador cambia sin que cambie la cookie y la copia del navegador enseñaría un número viejo hasta un minuto.

**En la portada `[ResponseCache]` no sirve:** las tarjetas llevan formularios, el token antifalsificación impone `Cache-Control: no-cache, no-store` y pisa cualquier `max-age`. Lo comprobamos con la cabecera real, y una prueba lo deja escrito. El apunte del profesor las junta (21.2.7) en un listado sin formularios; en el nuestro solo la caché de salida funciona.

**Dos detalles de la portada**, los mismos que resuelve el profesor en su `Index`:

- **`TempData` solo se lee si la petición trae su cookie.** Leerlo obliga a guardarlo al terminar y eso fija o borra una cookie; una respuesta con `Set-Cookie` no entra en la caché. Quien acaba de crear un Funko llega con la cookie y ve su aviso de «creado»; una petición limpia no la lleva y su respuesta sí se guarda.
- **El layout omite el contador del carrito en esa página** (`ViewData["VistaCacheada"]`). Se guardaría un número viejo hasta que caducara la caché, y leerlo toca la sesión.

**Cómo se ve que funciona:** la cabecera `Age` solo aparece en las respuestas que salen de la caché. La primera petición de un navegador nunca la lleva: recibe la cookie de antifalsificación y esa respuesta no se guarda. El `Cache-Control: no-cache, no-store` de la portada es normal, lo pone el servicio de antifalsificación y no impide la caché de salida (lo dice el profesor en su README).

**★ Decisiones nuestras, que no están en los apuntes:**

- `Accept-Language` en la clave de la portada: la cultura también puede venir de esa cabecera sin cookie, y sin ella un navegador en inglés recibiría la hoja guardada en español.
- En Acerca de, la clave de la caché de salida lleva las unidades del carrito y la cultura en vez de la cookie entera, para que los visitantes anónimos con el carrito vacío compartan hoja. Aunque la página ya no pinta el contador, la dejamos como segunda barrera. Además la política rechaza a quien ha iniciado sesión; hoy esa segunda barrera es redundante (el botón «Salir» ya lleva su token antifalsificación y la caché se niega a guardarlo), pero es la regla que pide el profesor.
- `FunkoService` recibe la caché en memoria por constructor: la lista de categorías la piden el menú, Crear, Editar y Categoría, y así las cuatro se benefician.

### ★ Docker: lo que va más allá de la práctica

La práctica pide el Dockerfile por fases, su `.dockerignore` y arrancar la imagen con `-p` y `-e`. Eso está tal cual (apuntes del punto 25). Además hay un `docker-compose.yml` con PostgreSQL y Redis, que no se pide y que dejamos como ampliación, con estas decisiones:

- **La contraseña va en `.env`, y `.env` no va a git.** El profesor lo dice en 25.3.1: el fichero se queda en el servidor y el repositorio solo lleva una plantilla sin valores reales (`.env.example`). El `.env` se subió una vez por error y se sacó del repositorio; como sigue en el historial, esa contraseña ya no vale como secreta y habría que cambiarla en un despliegue real.
- **Sin usuario administrador en Producción.** La cuenta de administrador solo se crea en Development, porque su clave está escrita en el código. En un contenedor de producción nadie puede crear, editar o eliminar Funkos hasta que se decida cómo crear un administrador sin dejar una clave fija en el código.
- **Usuario sin privilegios** dentro del contenedor, para que un fallo de la aplicación no tenga permisos de administrador del sistema.
- **Volúmenes** para lo que no puede morir con el contenedor (apuntes 25.3.2): base de datos, imágenes subidas y claves de protección de datos.
- **Todo se probó arrancando de verdad**, y salieron dos fallos que compilar no detecta: el `HEALTHCHECK` apuntaba a un `/health` que no estaba mapeado (el contenedor salía siempre `unhealthy`) y el catálogo salía vacío porque el código leía `DateBase:Seed`, con una errata. Los dos están corregidos.

### ★ "Limpiar" es un enlace a la propia página

Un botón `type="reset"` solo restauraría los valores ya enviados tras un error de validación. Un enlace a `/Crear` deja el formulario realmente en blanco. El botón viene de la pizarra, no de los apuntes.

### La búsqueda ignora mayúsculas

Usa `EF.Functions.Like`, que en SQLite ignora mayúsculas en las letras sin acento. Con tildes no funciona: buscar "ÁNGEL" no encuentra "ángel". Lo detectó una prueba que fallaba antes del arreglo.

### Convenciones

Los tipos van en inglés (`Funko`, `Category`) y las propiedades en español (`Nombre`, `Anio`, `PrecioReferencia`), como en el enunciado y en las soluciones del profesor. Los proyectos compilan con `TreatWarningsAsErrors`; se silencia `CS1591` como hace el profesor, pero la documentación XML (en español) se escribe igualmente.

---

## ✅ Tests

```powershell
dotnet test --filter "TestCategory!=E2E"
```

**184 pruebas**, todas en verde, más **6 de navegador (E2E)** que necesitan la aplicación arrancada y se explican más abajo. Por eso la orden de arriba las excluye: un `dotnet test` a secas también las lanzaría y fallarían sin la aplicación. Siguen el patrón AAA, con las clases anidadas `CasosPositivos` y `CasosNegativos`.

| Nivel | Pruebas | Qué comprueban |
|-------|:-------:|----------------|
| Servicio de catálogo | 23 | Consulta, alta, edición y borrado contra EF Core en memoria, con una base de datos nueva por prueba, y la caché de categorías |
| Almacenamiento | 21 | Sobre una carpeta temporal real: tipos, tamaños, firmas, rutas trucadas y borrado seguro |
| Binder de decimales | 12 | Coma y punto, valores vacíos y formas rechazadas |
| Mappers | 10 | Entidad, DTO y formulario |
| Páginas (`PageModel`) | 22 | Con servicio y almacén simulados con Moq |
| **Integración** | 96 | La aplicación real por HTTP: catálogo, alta, edición y borrado, permisos de Admin, contador de visitas, caché de salida, selector de idioma y formato del precio |
| **E2E (Playwright)** | 6 | Un navegador real contra la aplicación arrancada |

No basta con comprobar lo que devuelve una página: se comprueba también **a quién llama y a quién no**. Por ejemplo, que un formulario inválido no llega al servicio, que el `GET` de Eliminar no borra nada, o que la imagen vieja solo se borra tras guardar los cambios (`Times.Never` es lo único que detecta que un cortocircuito se ha roto).

### ★ Integración con `WebApplicationFactory`

Las pruebas de integración arrancan la aplicación real en memoria, con páginas, servicios, EF y SQLite de verdad, y la usan con un `HttpClient` que se comporta como un navegador: guarda cookies, saca el token antifalsificación de cada formulario y no sigue las redirecciones solas, para poder comprobarlas.

Cada clase trabaja en una carpeta temporal con su propia base de datos y su propio `wwwroot`, que se borran al terminar: no tocan el `funkos.db` ni las imágenes del proyecto. El entorno es `Testing`, que crea el esquema pero no siembra datos; los pone cada prueba.

Cubren, entre otras cosas: el flujo completo de crear, editar y eliminar con imagen (con el fichero comprobado en disco), el rechazo de un `.png` con contenido falso y de un `.exe`, el nombre repetido, el 400 de un POST sin token, y que un `<script>` dentro de un nombre se escapa.

`WebApplicationFactory` aparece en los apuntes del profesor (punto 24, fuera de nuestro alcance) y sus `Program.cs` dejan `public partial class Program` para usarlo, pero ninguno de sus tests lo utiliza. Es decisión nuestra, pedida para tener pruebas de integración de verdad.

Se comprobó también que las pruebas detectan un fallo real: al desactivar a propósito el borrado de la imagen vieja, fallan justo las pruebas que deben.

### ★ Pruebas de navegador con Playwright (E2E)

Son las de la pizarra del 9 de diciembre: **Login**, **Comprar Funko** y **Crear Funko con imagen**, más una de portada (apuntes 24.3.2 y 24.3.5). Abren un Chromium de verdad, usan la aplicación ya arrancada y comprueban lo que se ve. Viven en `FunkoApp.Test/E2E` y llevan la etiqueta `E2E` (chuleta `00-comandos.md` del profesor, sección 7), para poder ejecutarlas aparte del resto.

| Prueba | Qué hace el robot |
|--------|-------------------|
| Portada | Abre el catálogo y comprueba que se ve un Funko de la semilla |
| Login | Entra con la cuenta Admin y ve **Salir** en la barra; con una clave mala ve el aviso y no entra |
| Comprar Funko | Sin sesión añade un Funko al carrito y **Comprar** lo manda al Login; entra, vuelve a la compra y la completa |
| Crear Funko con imagen | Como Admin rellena el formulario, sube una foto y comprueba que el Funko aparece en el catálogo con ella |

**Instalación, una sola vez por equipo.** Descarga Chromium (unos 150 MB) en el perfil del usuario, no en el proyecto:

```powershell
dotnet build FunkoApp.Test
```

```powershell
powershell -ExecutionPolicy Bypass -File .\FunkoApp.Test\bin\Debug\net10.0\playwright.ps1 install chromium
```

**Cómo se ejecutan.** Las pruebas **no arrancan la aplicación**: van contra la que ya está escuchando en `http://localhost:5147` (apunte 24.3.3), y en **Development**, porque necesitan la cuenta Admin y los Funkos que siembra el seeder. El orden importa, porque con la aplicación arrancada no se puede compilar (bloquea `FunkoApp.Shared.dll`):

1. Parar la aplicación si estaba corriendo.
2. Compilar:

```powershell
dotnet build FunkoApp.Test
```

3. Arrancarla sin recompilar, en otra terminal:

```powershell
$env:ASPNETCORE_ENVIRONMENT = 'Development'; dotnet run --no-build --project FunkoApp --no-launch-profile --urls http://localhost:5147
```

4. Lanzar solo las E2E, sin recompilar:

```powershell
dotnet test --no-build --filter "TestCategory=E2E"
```

Para **ver el navegador** hay que pedir ventana, y después vaciar la variable, porque si se queda puesta en la terminal se aplica a todo lo que se lance a continuación:

```powershell
$env:HEADED = '1'; dotnet test --no-build --filter "TestCategory=E2E"
```

```powershell
$env:HEADED = ''
```

Sin la aplicación arrancada, las E2E fallan con `ERR_CONNECTION_REFUSED`. Para ejecutar todo lo demás sin ellas:

```powershell
dotnet test --filter "TestCategory!=E2E"
```

**Lo que conviene saber:**

- **Sin secretos en las pruebas** (24.6): el correo y la clave del Admin se leen de las constantes de `IdentitySeeder`, no se copian.
- **Crear Funko deja datos de verdad:** un Funko y su foto en `wwwroot/uploads/funkos`, carpeta que el `.gitignore` ignora. Aun así, la prueba **borra lo que crea**, también si falla a mitad, y la página de Eliminar borra la foto del disco. El nombre lleva un identificador único para no chocar entre ejecuciones.
- **Se comprobó que detectan fallos:** con una clave mala, un Funko inexistente o una extensión de imagen equivocada, las pruebas caen donde deben.
- **Decisiones nuestras (★):** la orden `TestCategory!=E2E` (es la del profesor, al revés); subir la foto como un PNG de 1×1 píxel creado en memoria, sin fichero en el repositorio; y localizar la tarjeta de un Funko por su clase `.card` y su nombre, porque la tarjeta no tiene identificador y no tocamos su código para añadirlo.
- **Ver el carrito no exige sesión; comprar sí.** Es nuestra lectura de la pizarra del 3 de diciembre.

---

## 🧰 Tecnologías

| Tecnología | Para qué | Versión |
|------------|----------|---------|
| .NET / C# | Plataforma y lenguaje (primary constructors) | 10 / 14 |
| ASP.NET Core Razor Pages | Presentación | 10 |
| EF Core + SQLite | Persistencia | 10.0.12 |
| Npgsql (EF Core + PostgreSQL) | Persistencia en Docker Compose | 10.0.3 |
| Microsoft.Extensions.Caching.StackExchangeRedis | Sesión en Docker Compose | 10.0.14 |
| Docker | Imagen por fases y Compose | - |
| Bootstrap | Estilos | el de la plantilla |
| NUnit | Pruebas | 4.3.2 |
| FluentAssertions | Aserciones | 6.12.2 |
| Moq | Simulacros | 4.20.72 |
| Microsoft.AspNetCore.Mvc.Testing | Integración | 10.0.12 |

---

## 🔀 Cómo se ha trabajado con git

- Flujo `feature/x` → `dev` → `main`. `dev` es la rama por defecto y `main` solo recibe releases.
- Cada cambio entra por un Pull Request con su merge commit, y la rama se borra al fusionarlo.
- Commits atómicos, con Conventional Commits en español (`feat:`, `fix:`, `docs:`, `test:`, `refactor:`, `chore:`). No se reescribe el historial: los fallos se quedan a la vista.

---

## 🚧 Qué queda fuera

Dicho claro, para que no haya sorpresas:

- **Pendiente o a medias:** la publicación en un servicio en la nube y la integración continua (`.github/workflows/despliegue.yml`) no existen todavía; el Docker local sí. Hay textos en español, inglés y japonés, con su enlace en el menú, pero solo el catálogo y los precios del catálogo están traducidos: Login, Registro, Compra, Eliminar y los formularios siguen en español. En Producción no hay cuenta de administrador. La caché de salida, `[ResponseCache]` en Acerca de y la compresión funcionan. No se usa el middleware de caché de respuesta del servidor (`AddResponseCaching`): la caché de salida ya cumple ese papel, y `[ResponseCache]` solo pone la cabecera para el navegador.
- **De la práctica escrita pero no de la pizarra:** el Tag Helper del sello "nuevo", las etiquetas y el estado `Activo`. `EsNovedad` y `Activo` están en el modelo, pero `Activo` no se usa y `EsNovedad` se guarda sin mostrarse en ninguna parte.
- **Imágenes huérfanas en Development:** la base de datos se recrea en cada arranque, pero `wwwroot/uploads/funkos` no se limpia, así que las imágenes subidas de ejecuciones anteriores quedan sueltas. Fuera de Development la base de datos no se borra al arrancar, así que no se acumulan por esta causa.
- **Sin migraciones de EF Core:** el esquema se crea con `EnsureCreated`. Vale para este proyecto, no para uno que evolucione.
- **Sin paginación:** el catálogo carga todos los Funkos.
- **El precio sigue la cultura, también la moneda:** todas las páginas usan `ToString("C")` con la cultura activa, como en los apuntes (22.5.1): `12,10 €` en español y `$12.10` en inglés, sin convertir el importe. En japonés sale en yenes y sin decimales (`￥12`), que es lo que da esa cultura. Si la tienda cobrara en una sola moneda, habría que fijarla; los apuntes no lo piden.
- **"Limpiar" solo existe en Crear:** en Editar el formulario viene relleno y la pizarra no deja claro qué significaría limpiarlo.
- **Cobertura de código no medida:** hay 190 pruebas (184 más 6 E2E), pero no se ha calculado el porcentaje.
