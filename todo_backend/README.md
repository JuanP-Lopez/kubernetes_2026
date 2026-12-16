# Exercise 2.8 – The Project, Step 11

Persist Todo App data in a PostgreSQL database running as a Kubernetes StatefulSet.
- Deployed PostgreSQL 16 using a StatefulSet with one replica.
- Created a 1Gi persistent volume claim using the `local-path` StorageClass.
- Configured database credentials through a Kubernetes Secret.
- Configured database connection settings through a ConfigMap.
- Integrated the ASP.NET Core backend with PostgreSQL using Npgsql 11.0.0.
- Implemented persistent `GET /todos` and `POST /todos` operations.

## Deployment

```powershell
kubectl apply -f .\todo_backend\manifests\postgres-configmap.yaml
kubectl apply -f .\todo_backend\manifests\postgres.yaml

docker build -t todo_backend:2.8 .\todo_backend
k3d image import todo_backend:2.8 -c k3s-default

kubectl apply -f .\todo_backend\manifests\deployment.yaml
```

## Verification

- PostgreSQL Pod reached `Running` state.
- Persistent volume claim reached `Bound` state.
- Database table `todos` was created successfully.
- Created and retrieved Todo records through the API.
- Verified stored records directly using PostgreSQL.
- Deleted and recreated the backend Pod and confirmed that Todo records remained available.

## Conclusion

Todo App now stores its data in PostgreSQL, ensuring persistence across backend Pod restarts.