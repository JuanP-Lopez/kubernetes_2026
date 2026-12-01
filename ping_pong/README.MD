# 1.9 — Ping-pong

## Description

A simple ASP.NET Core application that exposes an HTTP endpoint to return a `pong` response with an incrementing counter.
The counter starts at `0` and increases by one every time the endpoint receives a request.

This exercise introduces a second application into the Kubernetes environment and prepares a shared Ingress configuration with the Log output application.

## Endpoint

`/pingpong` 

Returns `pong` followed by the current counter value. |

### Example response

```text
pong 0
pong 1
pong 2
```

Each request increments the counter by one.

## Docker

Build the image
```powershell
docker build -t ping_pong:1.9 .
```

Import the image into k3d
```powershell
k3d image import ping_pong:1.9 -c k3s-default
```

## Kubernetes

The application will be deployed to the existing `k3s-default` cluster.

Deployment
```
kubectl apply -f .\ping_pong\manifests\deployment.yaml
```

Service
```
kubectl apply -f .\ping_pong\manifests\service.yaml
```

Ingress
```
kubectl apply -f .\ping_pong\manifests\ingress.yaml
```

Ping-Pong will share an Ingress resource with the Log Output application.
The shared Ingress will route requests according to their paths:

`/pingpong` for Ping-Pong application
`/` for Log Output application