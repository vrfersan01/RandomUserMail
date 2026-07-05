# Usuario Random + Correo Temporal

Aplicación de escritorio en C# (WinForms) que genera un perfil de usuario ficticio y le asocia un correo temporal **real**, capaz de recibir mensajes. Permite consultar la bandeja de entrada y leer el contenido de cada mensaje directamente desde la app.

## Cómo funciona

1. El usuario pulsa **Generar perfil**.
2. La app pide un usuario aleatorio a la **Random User API** (nombre, género, país, usuario y contraseña).
3. A continuación, genera automáticamente una dirección de correo real con la **API de Guerrilla Mail**.
4. El perfil se muestra en pantalla, con un avatar circular con las iniciales del usuario.
5. Al pulsar **Ver bandeja**, la app consulta los mensajes recibidos en ese correo temporal.
6. Al hacer clic en un mensaje de la lista, se abre un panel con el remitente, asunto y cuerpo completo.

## APIs utilizadas

| API | Uso | Documentación |
|---|---|---|
| Random User API | Generar el perfil ficticio (nombre, país, género, login) | https://randomuser.me/ |
| Guerrilla Mail API | Generar la dirección temporal, listar mensajes y leer su contenido | https://www.guerrillamail.com/GuerrillaMailAPI.html |

Ambas son gratuitas, sin necesidad de API key ni registro.

## Estructura del proyecto

```
RandomUserMail/
├─ Models/
│  ├─ RespuestaUsuarios.cs      # Raíz de randomuser.me: { "results": [...] }
│  ├─ Usuario.cs                # Un usuario: género, nombre, ubicación, login
│  ├─ NombreUsuario.cs          # Nombre y apellido
│  ├─ UbicacionUsuario.cs       # País
│  ├─ LoginUsuario.cs           # Usuario y contraseña
│  ├─ RespuestaDireccion.cs     # Respuesta de get_email_address
│  ├─ RespuestaListaMensajes.cs # Respuesta de get_email_list (lista + metadatos)
│  ├─ MensajeResumen.cs         # Un mensaje en la lista (sin cuerpo)
│  └─ MensajeCompleto.cs        # Un mensaje leído (con cuerpo)
├─ Services/
│  ├─ RandomUserService.cs      # Llama a randomuser.me y deserializa
│  └─ TempMailService.cs        # Generar dirección, listar mensajes, leer mensaje
├─ Form1.cs                     # Interfaz gráfica y lógica de eventos
└─ Program.cs                   # Punto de entrada de la aplicación
```

## Requisitos

- .NET (Windows Forms App)
- Conexión a internet

No requiere paquetes NuGet adicionales: `HttpClient` y `System.Text.Json` vienen incluidos en .NET.

## Ejecución

1. Clona el repositorio.
2. Ábrelo con Visual Studio.
3. Ejecuta el proyecto (F5).
4. Pulsa **Generar perfil** y luego **Ver bandeja** para consultar el correo.

## Notas y limitaciones conocidas

- **Sesión por `sid_token`**: Guerrilla Mail no usa cuentas ni contraseñas, sino un token de sesión que se genera al crear la dirección y se reenvía en cada llamada posterior (listar mensajes, leer mensaje).
- **Inconsistencia de tipos en la API**: el campo `mail_id` puede llegar como número o como texto según el endpoint. Se resuelve con `JsonSerializerOptions { NumberHandling = JsonNumberHandling.AllowReadingFromString }` al deserializar.
- **Expiración**: las direcciones y mensajes de Guerrilla Mail expiran pasada aproximadamente una hora de inactividad.
- Los datos del perfil (nombre, usuario, contraseña) son completamente ficticios, generados por Random User — no representan personas reales.

## Funcionalidades de la interfaz

- Avatar circular con las iniciales del usuario, generado dinámicamente con `GraphicsPath`.
- Etiquetas de email, nombre, usuario y contraseña copiables al portapapeles con un clic (con confirmación visual temporal).
- Bandeja de entrada en `DataGridView` de solo lectura, con columna oculta para el ID interno del mensaje.
- Panel de lectura que muestra remitente, asunto y cuerpo del mensaje seleccionado.

## Aprendizaje del proyecto

Este proyecto se hizo como práctica de:
- Consumo de múltiples APIs REST en una misma aplicación
- Manejo de sesión mediante token (`sid_token`) reenviado entre peticiones
- Deserialización de JSON con formas inconsistentes entre endpoints
- Programación asíncrona (`async`/`await`) en eventos de WinForms, incluyendo temporizadores (`Task.Delay`)
- Personalización visual de controles nativos de WinForms (avatares circulares, grids de solo lectura, etiquetas copiables)