# Exercise 1.13 – The Project, Step 7

The Todo application now includes its first basic todo functionality:

Todo input: A text field that accepts a maximum of 140 characters.
Send button: Added as the interface control for submitting new todos. It does not send or store data yet.
Todo list: Displays four hardcoded example tasks.

The interface is served directly by the ASP.NET Core application. The existing Lorem Picsum image functionality and persistent image cache remain unchanged. This exercise establishes the initial frontend structure for the todo functionality, which can be extended in future steps.

This exercise extends the Todo application by adding a random image from [Lorem Picsum](https://picsum.photos/1200).
The application downloads an image and caches it for 10 minutes. The cached image is stored in a Kubernetes Persistent Volume, ensuring that it survives container restarts.

The application uses the following storage structure:

```text
/app/cache/
├── image.jpg
└── metadata.txt
```

- `image.jpg`: downloaded image.
- `metadata.txt`: UTC timestamp indicating when the image was downloaded.

The cache directory is mounted from a Persistent Volume Claim.
1. When the application receives its first image request, it downloads an image from Lorem Picsum.
2. The image and its download timestamp are stored in the persistent volume.
3. Requests within the 10-minute cache period reuse the stored image.
4. Once the cache expires, the application serves the previous image and starts downloading a replacement in the background.
5. The next request receives the updated image once the download has completed.

The cache duration defaults to 600 seconds and can be adjusted using the `IMAGE_CACHE_DURATION_SECONDS` environment variable for testing.

Kubernetes storage
Two Kubernetes resources provide persistent storage:

- `todo-image-cache-pv.yaml`: defines the Persistent Volume.
- `todo-image-cache-pvc.yaml`: defines the Persistent Volume Claim.

The volume uses a hostPath directory:

```text
/var/lib/k3s/shared-data/todo-image-cache
```

The PV is associated with `k3d-k3s-default-agent-0` through node affinity.

The Deployment mounts the PVC at:
```text
/app/cache
```

This allows the cached image and metadata to remain available after the application container restarts.

The Todo application is deployed with:
- Deployment: `todo-app`
- Service: `todo-app-svc`
- Persistent Volume: `todo-image-cache-pv`
- Persistent Volume Claim: `todo-image-cache-pvc`
- Ingress: `todo-app-ingress`

The application uses one replica because its cache synchronization mechanism is process-local.

### Accessing the application

The application is exposed through Traefik using the following hostname:
```text
http://todo.localhost:8081/
```

The image endpoint is:
```text
http://todo.localhost:8081/image
```

On Windows, the following entry must be added to the hosts file:
```text
127.0.0.1 todo.localhost
```

The existing Ingress for Ping-pong and Log-output remains unchanged.

## Building and deploying

From the repository root:
```powershell
docker build -t todo_app:1.12 .\todo_app\
```

Import the image into the k3d cluster:
```powershell
k3d image import todo_app:1.12 -c k3s-default
```

Apply the Kubernetes manifests:
```powershell
kubectl apply -f .\persistent_volumes\todo-image-cache-pv.yaml
kubectl apply -f .\persistent_volumes\todo-image-cache-pvc.yaml
kubectl apply -f .\todo_app\manifests\deployment.yaml
kubectl apply -f .\todo_app\manifests\service.yaml
kubectl apply -f .\todo_app\manifests\ingress.yaml
```

Verify the Deployment:
```powershell
kubectl rollout status deployment/todo-app
kubectl get pods -l app=todo-app -o wide
kubectl get pv,pvc
```

## Screenshot

In the following screenshot we can see the endpoint that is accesible through a web browser.
![Todo App Web](./screenshots/todoapp_web.png)