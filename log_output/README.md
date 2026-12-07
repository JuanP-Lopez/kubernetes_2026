### Exercise 2.1 – Connecting Pods

The Log Output and Ping Pong applications now communicate through HTTP instead of sharing a persistent volume.

**Ping Pong**
- Added a `GET /pongs` endpoint that returns the current number of requests.
- The counter is maintained in application memory.
- The existing `/pingpong` endpoint continues to respond with the pong message and its sequence number.

**Log Output**
- Updated the reader application to use an `HttpClient`.
- It sends a GET request to `http://ping-pong-svc/pongs`.
- Kubernetes DNS resolves the Service name, allowing communication between Pods.
- The response includes the current Ping Pong counter alongside the generated logs.

**Kubernetes changes**
- Removed the `pingpong-log-pvc` volume mount from both Deployments.
- Retained the `emptyDir` volume used to share log files between the generator and reader containers.
- Kept the existing Services and Ingress configuration.

## Validation
- Verified that `/pingpong` returns sequential responses.
- Verified that Log Output retrieves and displays the Ping Pong counter.
- Confirmed that both Deployments rolled out successfully and no longer mount the shared persistent volume.

This exercise demonstrates inter-Pod HTTP communication through Kubernetes Services and internal DNS.