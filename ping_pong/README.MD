### Exercise 2.3 – Keep them separated

Created a dedicated Kubernetes namespace called `exercises` to organize the applications developed throughout the course.
- Created the `exercises` namespace.
- Moved the Log Output Deployment and Service into `exercises`.
- Moved the Ping-pong Deployment and Service into `exercises`.
- Moved the `ping-log-ingress` Ingress resource into `exercises`.
- Kept the project applications in the `default` namespace.

**Kubernetes configuration**
- Updated the application manifests to specify `namespace: exercises`.
- Preserved the existing container images, labels, selectors, volumes and node selectors.
- Maintained communication between Log Output and Ping-pong through Kubernetes Service DNS.
- Preserved the Traefik Ingress configuration and its existing routes.

## Deployment instructions

Create the namespace:
```bash
kubectl create namespace exercises
```

Apply the Ping-pong resources:
```bash
kubectl apply -f ping_pong/manifests/deployment.yaml
kubectl apply -f ping_pong/manifests/service.yaml
```

Apply the Log Output resources:
```bash
kubectl apply -f log_output/manifests/deployment.yaml
kubectl apply -f log_output/manifests/service.yaml
```

Verify that both Deployments are ready:
```bash
kubectl rollout status deployment/ping-pong -n exercises
kubectl rollout status deployment/log-output -n exercises
```

Move the Ingress to the new namespace. Remove the previous Ingress first to avoid duplicate routing rules for the same host:
```bash
kubectl delete ingress ping-log-ingress -n default
kubectl apply -f ping_pong/manifests/ingress.yaml
```

Remove the old Deployments and Services from the default namespace:
```bash
kubectl delete deployment log-output ping-pong -n default
kubectl delete service log-output-svc ping-pong-svc -n default
```

Resource verification
```bash
kubectl get deployments,services,ingress,pods -n exercises
kubectl get deployments,services,ingress,pods -n default
```

Validation
```bash
Invoke-RestMethod http://localhost:8081/
Invoke-RestMethod http://localhost:8081/pingpong
```

It's possible to validate the application sending a request to the endpoints
defined in previous exercises.