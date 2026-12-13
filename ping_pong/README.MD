# Exercise 2.7 — Stateful applications

Deploy PostgreSQL as a StatefulSet and modify the Ping-pong application to persist its request counter in the database.
- Deployed PostgreSQL 16 using a StatefulSet with one replica.
- Created a headless Service (`postgres-svc`).
- Configured a 1Gi PersistentVolumeClaim using the `local-path` StorageClass.
- Stored database credentials in a Kubernetes Secret.
- Integrated PostgreSQL into the ASP.NET Core application using Npgsql.
- Created the `ping_pong_counter` table automatically at application startup.
- Updated `/pingpong` to increment the database counter and `/pongs` to retrieve it.

All resources are deployed in the `exercises` namespace.

## Deployment

Build and import the application image:
```powershell
docker build -t ping_pong:2.7 .\ping_pong\
k3d image import ping_pong:2.7 -c k3s-default
```

Apply the PostgreSQL and Ping-pong manifests:
```powershell
kubectl apply -f .\ping_pong\manifests\postgres.yaml
kubectl apply -f .\ping_pong\manifests\deployment.yaml
```

Verify the resources:
```powershell
kubectl get pods,pvc,svc -n exercises
```

## Verification

Test the application:
```powershell
Invoke-RestMethod http://localhost:8081/pingpong
Invoke-RestMethod http://localhost:8081/pongs
```

Check the database counter:
```powershell
kubectl exec -n exercises postgres-0 -- psql -U pingpong -d pingpong -c "SELECT * FROM ping_pong_counter;"
```

## Result

Successfully deployed a stateful PostgreSQL database and integrated it with Ping-pong. The counter persists across Pod restarts through Kubernetes persistent storage.

## Screenshot

In the following screenshot we can see the application counter after consulting both endpoint and Database.
![Results on Terminal](./screenshots/terminal_postgres.png)