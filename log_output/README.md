# Exercise 2.5 — Documentation and ConfigMaps

Configure the Log Output application using a Kubernetes ConfigMap to externalize application configuration.
The exercise demonstrates how to provide configuration to containers through:
- Environment variables.
- Files mounted as volumes.

The application must display both configuration values alongside its existing log output and Ping-pong counter.
The `log-reader` container consumes the ConfigMap through an environment variable and a mounted volume.

```text
Namespace: exercises

ConfigMap: log-output-config
    ├── MESSAGE = "hello world"
    └── information.txt = "this text is from file"
             │
             ▼
       log-output Pod
       ├── log-generator
       │     └── shared-logs (emptyDir)
       │
       └── log-reader
             ├── MESSAGE (environment variable)
             ├── /usr/src/app/config/information.txt
             └── shared-logs (emptyDir)
```


Apply the configuration:
```powershell
kubectl apply -f .\log_output\manifests\configmap.yaml
```

Apply the updated Deployment:
```powershell
kubectl apply -f .\log_output\manifests\deployment.yaml
```

Check the rollout:
```powershell
kubectl rollout status deployment/log-output -n exercises
```

Verify ConfigMap Integration
```powershell
kubectl exec -n exercises deployment/log-output -c log-reader -- printenv MESSAGE
```

Expected output:
```text
hello world
```

Verified the mounted file:
```powershell
kubectl exec -n exercises deployment/log-output -c log-reader -- cat /usr/src/app/config/information.txt
```

Expected output:
```text
this text is from file
```

Build the updated reader image:
```powershell
docker build -t log-reader:2.1 .\log_output\reader\
```

Import the image into the k3d cluster:
```powershell
k3d image import log-reader:2.1 -c k3s-default
```

Restart the Deployment:
```powershell
kubectl rollout restart deployment/log-output -n exercises
```

Wait for the rollout:
```powershell
kubectl rollout status deployment/log-output -n exercises
```

Test the application through the Ingress:
```powershell
Invoke-RestMethod http://localhost:8081/
```

The response includes:
```text
file content: this text is from file
env variable: MESSAGE=hello world
<timestamp> : <generated-uuid>
Ping / Pongs: 0
```

## Screenshots

![Output](./screenshots/configdeployment.png)