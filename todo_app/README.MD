## Exercise 2.6 — The project, step 10

Remove hardcoded operational configuration from the application source code and provide configuration to Kubernetes Pods through environment variables.

### Implementation
- Externalized application ports using the `PORT` environment variable.
- Moved the Todo Backend URL and HTTP timeout settings into environment variables.
- Externalized image cache path, cache duration, image source URL, and download timeout.
- Externalized the shutdown endpoint setting.
- Created a Kubernetes ConfigMap named `todo-config` in the `project` namespace.
- Configured Todo App to consume ConfigMap values through `envFrom`.
- Configured Todo Backend to consume its port through `configMapKeyRef`.

### Deployment

Built and imported the updated Docker images:

- `todo_app:2.3`
- `todo_backend:2.3`

Updated both Kubernetes Deployments and verified successful rollouts.