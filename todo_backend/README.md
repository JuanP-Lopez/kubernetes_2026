# Exercise 2.9 – The Project, Step 12

Automatically generate a new Todo every hour containing a randomly selected Wikipedia article URL.
- Created a Kubernetes CronJob scheduled to run every hour.
- Used `curl` to request a random Wikipedia article.
- Retrieved the final URL after following Wikipedia's redirect.
- Sent a POST request to the Todo backend.
- Stored generated Todos in PostgreSQL through the existing API.

## Deployment

Apply cronjob:
```powershell
kubectl apply -f .\todo_backend\manifests\cronjob.yaml
```

## Verification

Verify the cronjob with a simple job:
```powershell
kubectl get cronjob -n project

kubectl create job wikipedia-todo-test `
  --from=cronjob/wikipedia-todo -n project

kubectl wait --for=condition=complete job/wikipedia-todo-test `
  -n project --timeout=180s

kubectl logs job/wikipedia-todo-test -n project
```

- Confirmed successful Wikipedia redirection.
- Verified that the generated Todo was created through the backend API.
- Confirmed the generated Todo was stored in PostgreSQL.

## Screenshot

The CronJob automatically generates Wikipedia reading reminders every hour.

Cronjob tested succesfully.
![Terminal](./screenshot/cronjob.png)