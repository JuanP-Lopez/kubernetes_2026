### Exercise 2.2 – The Project, Step 8

Separated Todo management from the Todo App by introducing a dedicated Todo Backend service.

**Todo Backend**
- Created a new ASP.NET Core application.
- Implemented endpoint `GET /todos` to retrieve all TODOs.
- Implemented endpoint `POST /todos` to create new TODOs.
- Added basic input validation.
- Stores TODOs in application memory.

**Todo App**
- Updated the server-side rendering logic to retrieve TODOs from Todo Backend.
- Updated the form to submit new TODOs through the Todo App.
- Added HTTP communication using `HttpClient` and JSON serialization.
- Preserved the existing Lorem Picsum image functionality and persistent image cache.

**Kubernetes changes**
- Created a Deployment for `todo-backend`.
- Created the `todo-backend-svc` ClusterIP Service.
- Configured Todo App with `TODO_BACKEND_URL=http://todo-backend-svc`.
- Updated the Todo App image to version `2.2`.
- Kept the existing image cache PersistentVolumeClaim intact.

## Screenshots

Terminal showing the configured parameters for this exercise.
![Terminal](./screenshot/terminal.png)

Application running on browser.
![Web](./screenshot/todoapp_web_running.png)

UI after the addition of a new task.
![Web](./screenshot/todoapp_web_add.png)