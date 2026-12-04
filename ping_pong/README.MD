# Exercise 1.11 – Persisting Data

This exercise introduces persistent storage in Kubernetes by sharing data between two independent applications: Ping-pong and Log output. The Ping-pong application stores its request counter in a file, while the Log output application reads that file and displays the counter alongside its generated log entries.

The objective is to preserve application data beyond the lifecycle of an individual Pod.

The exercise uses two Kubernetes workloads:

- **Ping-pong:** handles HTTP requests and updates the request counter.
- **Log output:** runs two containers in the same Pod:
  - `log-generator`: generates timestamped random strings.
  - `log-reader`: serves the generated logs and reads the Ping-pong counter.

Both application workloads mount the same PersistentVolumeClaim.

The Log output Pod also uses an `emptyDir` volume to share generated logs between its two containers.

### Storage configuration

- Storage capacity: 1 GiB
- Access mode: `ReadWriteOnce`
- Volume type: `hostPath`
- Reclaim policy: `Retain`
- Storage path: `/var/lib/k3s/shared-data/pingpong-log`
- Node affinity: `k3d-k3s-default-agent-0`

Both application Pods are scheduled on the same node because the local volume is restricted to that node.

## Implementation

Ping-pong
The application stores its request counter in:
`/usr/src/app/pingpong/pingpong.txt`

When a request reaches `/pingpong`, the application increments the counter and writes the updated value to the persistent file.
The counter is restored from the file when the application starts again.

Log output
The `log-reader` container mounts the same PersistentVolumeClaim and reads the counter file.
The HTTP endpoint at `/` returns the generated log entries and the current Ping-pong request count.

## Deployment

The persistent storage resources are applied separately:
```bash
kubectl apply -f ./persistent_volumes/
```

The application images are built and imported into the k3d cluster:
```bash
docker build -t ping_pong:1.11 ./ping_pong/
docker build -t log-reader:1.11 ./log_output/reader/
k3d image import ping_pong:1.11 log-reader:1.11 -c k3s-default
```

The application Deployments are then applied:
```bash
kubectl apply -f ./ping_pong/manifests/deployment.yaml
kubectl apply -f ./log_output/manifests/deployment.yaml
```

## Verification

Volumes configured:
![Volumes](./screenshots/volumes.png)

![Lectures](./screenshots/lectures.png)