# ELECTIVA2 - API de Tareas

Instrucciones rápidas para ejecutar la API y probarla con Postman.

Requisitos
- .NET 10 SDK instalado
- Postman (o similar)

Ejecutar la API
1. Abrir terminal en la carpeta del proyecto (donde está `ELECTIVA2.csproj`).
2. Ejecutar:

```
dotnet run
```

3. Ver la URL donde escucha la app en la consola (normalmente `https://localhost:<port>` o `http://localhost:<port>`). Usa la URL HTTPS si la aplicación muestra puerto HTTPS (la app usa `UseHttpsRedirection()`).

Rutas disponibles
- `POST   /api/task`                - Crear una tarea
- `GET    /api/task`                - Obtener todas las tareas
- `GET    /api/task/{id}`           - Obtener una tarea por id
- `PUT    /api/task/{id}`           - Actualizar una tarea completa
- `DELETE /api/task/{id}`           - Eliminar una tarea
- `PATCH  /api/task/{id}/completar` - Marcar una tarea como completada

Notas
- El servicio usa almacenamiento en memoria; los datos se pierden al detener la aplicación.
- Usar siempre la URL base y puerto que muestre tu instancia local.

Ejemplos para Postman

1) Crear tarea (POST)
- Method: `POST`
- URL: `https://localhost:7278/api/task` (ajusta puerto)
- Headers: `Content-Type: application/json`
- Body (raw JSON):

```
{
  "title": "Comprar leche",
  "description": "Ir al supermercado",
  "isCompleted": false
}
```
- Respuesta esperada: `201 Created`. La respuesta contiene la tarea creada y el header `Location` apunta a `GET /api/task/{id}`.

2) Obtener todas las tareas (GET)
- Method: `GET`
- URL: `https://localhost:7278/api/task`
- Respuesta: `200 OK` con un array de tareas.

3) Obtener tarea por id (GET)
- Method: `GET`
- URL: `https://localhost:7278/api/task/1`
- Respuesta: `200 OK` con la tarea o `404 Not Found` si no existe.

4) Actualizar tarea (PUT)
- Method: `PUT`
- URL: `https://localhost:7278/api/task/1`
- Headers: `Content-Type: application/json`
- Body (raw JSON):

```
{
  "title": "Comprar leche y pan",
  "description": "Supermercado local",
  "isCompleted": false
}
```
- Respuesta: `204 No Content` si la actualización fue exitosa, `404` si no existe.

5) Eliminar tarea (DELETE)
- Method: `DELETE`
- URL: `https://localhost:7278/api/task/1`
- Respuesta: `204 No Content` si se eliminó, `404` si no existe.

6) Marcar como completada (PATCH)
- Method: `PATCH`
- URL: `https://localhost:7278/api/task/1/completar`
- No body necesario
- Respuesta: `204 No Content` si se marcó como completada, `400 Bad Request` si ya estaba completada, `404` si no existe.

Problemas comunes
- 405 Method Not Allowed: asegúrate de usar la ruta correcta y el verbo HTTP correcto (por ejemplo, `PUT` en `/api/task/{id}`, no en `/api/task`).
- Verifica el puerto y si debes usar `http` o `https` según la consola al iniciar la app.
- Añade header `Content-Type: application/json` para requests con body JSON.

Contacto
- Proyecto local: `ELECTIVA2` (controlador `TareasController` en `ELECTIVA2/Controllers/TasksController.cs`).

