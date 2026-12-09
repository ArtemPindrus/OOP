```mermaid
sequenceDiagram
    actor User
    participant OS as OrderService
    participant Repo as Repository
    participant PG as PaymentGateway
    participant N as Notifier

    User->>+OS: place(order)
    OS->>+Repo: save(order)
    Repo-->>-OS: saved
    OS->>+PG: charge(order.total, paymentDetails)
    PG-->>-OS: result

    alt payment succeeded
        OS->>N: send(confirmation)
        OS-->>User: order confirmed
    else payment declined
        OS->>Repo: cancel(order)
        OS-->>User: payment declined
    end
    deactivate OS
```