# Exercise 2.4 – The project, step 9

Create a dedicated Kubernetes namespace called `project` and move all resources related to the Todo application project into it.
The `project` namespace will be used for all future project-related exercises, keeping project resources separated from the course exercise workloads.


The following resources were moved to `project`:
- Todo App Deployment
- Todo App Service
- Todo Backend Deployment
- Todo Backend Service
- Todo App Ingress
- Todo image cache PersistentVolumeClaim

The `todo-image-cache-pv` PersistentVolume remains cluster-scoped because PersistentVolumes are not namespaced resources.

Manifest changes
The following manifests were updated by adding `namespace: project` under their respective `metadata` sections:
| Manifest | Resource |
|---|---|
| `todo_app/manifests/deployment.yaml` | Deployment `todo-app` |
| `todo_app/manifests/service.yaml` | Service `todo-app-svc` |
| `todo_app/manifests/ingress.yaml` | Ingress `todo-app-ingress` |
| `todo_backend/manifests/deployment.yaml` | Deployment `todo-backend` |
| `todo_backend/manifests/service.yaml` | Service `todo-backend-svc` |
| `persistent_volumes/todo-image-cache-pvc.yaml` | PVC `todo-image-cache-pvc` |

## Applying the changes

Run the following commands from the repository root:

Create the namespace
```powershell
kubectl create namespace project --dry-run=client -o yaml | kubectl apply -f -
```

Validate the manifests
Before applying the resources, validate the updated manifests:
```powershell
kubectl apply -f .\todo_app\manifests\deployment.yaml
kubectl apply -f .\todo_app\manifests\service.yaml
kubectl apply -f .\todo_backend\manifests\deployment.yaml
kubectl apply -f .\todo_backend\manifests\service.yaml
kubectl apply -f .\todo_app\manifests\ingress.yaml

kubectl apply -f .\persistent_volumes\todo-image-cache-pvc.yaml
```

## Migrate the persistent storage

First, stop Todo App to ensure that no Pod is using the volume:
```powershell
kubectl scale deployment todo-app --replicas=0 -n default
kubectl rollout status deployment/todo-app -n default
kubectl get pods -n default -l app=todo-app
```

Once the Pod has terminated, delete the old PVC:
```powershell
kubectl delete pvc todo-image-cache-pvc -n default
```

Clear the old claim reference:
```powershell
kubectl patch pv todo-image-cache-pv -p '{"spec":{"claimRef":null}}'
```

Verify that the PV is available:
```powershell
kubectl get pv todo-image-cache-pv
```

The expected status is `Available`. Now create the new PVC in the `project` namespace:

```powershell
kubectl apply -f .\persistent_volumes\todo-image-cache-pvc.yaml
```

Verify that the PVC and PV are bound:
```powershell
kubectl get pvc todo-image-cache-pvc -n project
kubectl get pv todo-image-cache-pv
```

The expected result is:
- PVC status: `Bound`
- PV status: `Bound`
- PV claim: `project/todo-image-cache-pvc`

This procedure reuses the existing PersistentVolume and its data instead of creating a new storage volume.

## Test the application 

Test the application through the existing external address:
`http://todo.localhost:8081`

### Remove the old resources from default

Once the new application and Ingress have been verified, remove the previous Deployments and Services:
```powershell
kubectl delete deployment todo-app -n default
kubectl delete deployment todo-backend -n default
kubectl delete service todo-app-svc -n default
kubectl delete service todo-backend-svc -n default
```

The old PVC was already deleted during the storage migration. Also, delete the previous Ingress before applying
the updated one.