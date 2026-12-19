# Architecture

How the **Products service** could form part of an event-driven microservices architecture,
alongside **Orders**, **Payments** and **Notifications** services.

## Diagram

```
                         ┌──────────────────────┐
                         │   React front end    │
                         └──────────┬───────────┘
                                    │ HTTPS (REST)
                         ┌──────────▼───────────┐
                         │     API Gateway      │  routing, authentication
                         └──┬────────┬───────┬──┘
                REST        │        │       │        REST
          ┌─────────────────┘        │REST   └─────────────────┐
          │                          │                         │
┌─────────▼─────────┐      ┌─────────▼─────────┐     ┌─────────▼─────────┐
│ Products service  │      │  Orders service   │     │ Payments service  │
│  (this project)   │      │                   │     │                   │
└───┬───────────▲───┘      └───┬───────────▲───┘     └───┬───────────▲───┘
    │           │              │           │             │           │
┌───▼────┐      │          ┌───▼────┐      │         ┌───▼────┐      │
│Products│      │          │ Orders │      │         │Payments│      │
│   DB   │      │          │   DB   │      │         │   DB   │      │
└────────┘      │          └────────┘      │         └────────┘      │
    publish     │ subscribe     publish    │ subscribe    publish    │ subscribe
    │           │              │           │             │           │
┌───▼───────────┴──────────────▼───────────┴─────────────▼───────────┴───┐
│              Message broker (e.g. RabbitMQ / Azure Service Bus)        │
│   events: ProductCreated · OrderPlaced · PaymentCompleted/Failed       │
└───────────────────────────────────┬────────────────────────────────────┘
                                    │ subscribe
                         ┌──────────▼───────────┐
                         │ Notifications service│  emails / SMS to customers
                         └──────────────────────┘
```

## Events

| Event | Published by | Consumed by | Why |
|---|---|---|---|
| `ProductCreated` | Products | Orders | Orders keeps its own copy of product name and price, so it never has to call Products when an order is placed. |
| `OrderPlaced` | Orders | Payments, Notifications | Payments charges the customer. Notifications sends an "order received" email. |
| `PaymentCompleted` / `PaymentFailed` | Payments | Orders, Notifications | Orders marks the order as paid or cancelled. Notifications tells the customer. |

## Example flow: placing an order

1. An admin creates a product through `POST /api/products`. The Products service saves it and publishes **`ProductCreated`**.
2. The Orders service receives `ProductCreated` and stores the product details it needs.
3. A customer places an order. The Orders service saves it and publishes **`OrderPlaced`**.
4. The Payments service receives `OrderPlaced`, takes the payment and publishes **`PaymentCompleted`** (or `PaymentFailed`).
5. The Orders service receives the payment result and updates the order status.
6. The Notifications service emails the customer at each step.

## Key ideas

- **Database per service.** Each service owns its own data. No service reads another service's database.
- **Synchronous for users, asynchronous between services.** The front end calls services through the API gateway using REST. Services talk to each other only through events on the message broker.
- **Loose coupling.** Products doesn't know who listens to `ProductCreated`. New consumers, such as a Search or Inventory service, can subscribe without changing Products.
- **Resilience.** If Payments is down, events wait on the broker and are processed when it comes back, so no order is lost.
- **Independent scaling and deployment.** Each service can be released and scaled on its own.