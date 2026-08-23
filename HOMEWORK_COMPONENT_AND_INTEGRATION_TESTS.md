# Homework: Component and Integration Tests

> **Goal:** Explore the MeetingFlow microservice architecture, decide where the
> important test boundaries are, and implement a small test pyramid. The task
> describes behavior to verify, but you choose the test level, dependencies,
> tools, and environment lifecycle.

---

## Part 0 — Make sure the system works

Start the microservice application:

```bash
cd MeetingFlow.Microservices
docker compose up --build
```

Verify that:

- Gateway is healthy at `http://localhost:8080/health`;
- `GET http://localhost:8080/meetings` returns data;
- PostgreSQL, RabbitMQ, and the backend services are running.

When you finish exploring, press `Ctrl+C` in the terminal where Docker Compose
is running. This stops the services.

If you also want to remove the stopped containers and the Compose network, run:

```bash
docker compose down
```

---

## Part 1 — Design the test strategy first

Review the architecture in `MeetingFlow.Microservices/README.md` and inspect
the `Gateway`, `Managers`, `Engines`, and `Accessors` folders.

Identify:

- the public boundary of the complete backend;
- the boundary of each individual microservice;
- synchronous HTTP dependencies;
- asynchronous messaging dependencies;
- infrastructure owned by or required by each service.

Before writing tests, think about how you would fill out this table:

| Area | Proposed test level | Entry point | What should be real? | What can be replaced? |
| --- | --- | --- | --- | --- |
| Scheduling rules | <span style="color: cyan">Component</span> | <span style="color: cyan">SchedulingEngine HTTP API</span> | <span style="color: cyan">SchedulingEngine</span> | <span style="color: cyan">Nothing</span> |
| Data persistence | <span style="color: cyan">Component</span> | <span style="color: cyan">DataAccessor HTTP API</span> | <span style="color: cyan">DataAccessor + PostgreSQL</span> | <span style="color: cyan">Other services</span> |
| Registration orchestration | <span style="color: cyan">Component</span> | <span style="color: cyan">RegistrationsManager HTTP API</span> | <span style="color: cyan">RegistrationsManager</span> | <span style="color: cyan">DataAccessor, SchedulingEngine, RabbitMQ</span> |
| Notification delivery | <span style="color: cyan">Integration</span> | <span style="color: cyan">RegistrationsManager POST /registrations</span> | <span style="color: cyan">RegistrationsManager, RabbitMQ, NotificationsAccessor, PostgreSQL</span> | <span style="color: cyan">DataAccessor and SchedulingEngine</span> |
| Complete registration flow | <span style="color: cyan">System</span> | <span style="color: cyan">Gateway POST /registrations</span> | <span style="color: cyan">All services, PostgreSQL, and RabbitMQ</span> | <span style="color: cyan">Nothing</span> |

---

## Part 2 — Add component tests

Choose one microservice and cover one or two meaningful behaviors with
component tests.

Possible candidates include `SchedulingEngine`, `DataAccessor`, and
`RegistrationsManager`, but the choice and the scenarios are yours.

First identify the selected service's responsibility and choose behaviors that
give useful confidence in that responsibility. Decide which dependencies should
remain real, which may be controlled or replaced, and what observable result
will prove the behavior.

### <span style="color: cyan">My component-test choice</span>

- <span style="color: cyan">Service: SchedulingEngine.</span>
- <span style="color: cyan">Behaviors: available/full capacity and negative-value validation.</span>
- <span style="color: cyan">Real: the complete SchedulingEngine HTTP application.</span>
- <span style="color: cyan">Replaced: nothing; this service has no external dependencies.</span>
- <span style="color: cyan">Evidence: HTTP status and the returned capacity result.</span>

<span style="color: cyan">We component-tested one complete microservice through HTTP. Routing, JSON serialization, validation, and scheduling logic are real, but unrelated services and Docker are not started.</span>

---

## Part 3 — Add one targeted integration test

Choose an integration between two real application components and prove that
they can communicate using their production contract.

Possible boundaries include:

- a producer and consumer communicating through RabbitMQ;
- a Manager communicating with a downstream service over HTTP.

The test should answer one focused question: **are these two components really
compatible?**

Do not start the complete MeetingFlow system for this test. Components unrelated
to the selected integration should remain outside its boundary.

### <span style="color: cyan">My targeted integration</span>

- <span style="color: cyan">Boundary: RegistrationsManager's real SchedulingEngineClient to the real SchedulingEngine HTTP API.</span>
- <span style="color: cyan">Question: are the production client and server compatible?</span>
- <span style="color: cyan">Real: the Manager client, HTTP request/response, SchedulingEngine, and shared contract.</span>
- <span style="color: cyan">Outside the boundary: Gateway, DataAccessor, PostgreSQL, RabbitMQ, and unrelated services.</span>
- <span style="color: cyan">Lifecycle: WebApplicationFactory starts and stops SchedulingEngine in memory.</span>

<span style="color: cyan">We integration-tested the real RegistrationsManager HTTP client against the real SchedulingEngine. WebApplicationFactory starts the service automatically, so Docker and a manually running backend are not needed. The test proves that both sides agree on the URL and JSON contract.</span>

---

## Part 4 — Add one backend system test

Cover the complete registration flow through the public backend boundary:

```text
Gateway → RegistrationsManager → DataAccessor → PostgreSQL
                           ├→ SchedulingEngine
                           └→ RabbitMQ → NotificationsAccessor → PostgreSQL
```

The test should prove that:

1. a registration can be created through Gateway;
2. the saved registration can be read again;
3. the registration notification is eventually created.

Use real services and real infrastructure for this flow. Decide how to run the
environment, prepare the scenario, observe the result, and handle the data.

Do not repeat every component-test scenario here. One critical happy path is
enough to prove that the deployed system works together.

### <span style="color: cyan">My backend system test</span>

- <span style="color: cyan">Entry point: Gateway HTTP API.</span>
- <span style="color: cyan">Flow: create a unique attendee, choose a Published meeting, and create a registration.</span>
- <span style="color: cyan">Persistence proof: read the registration again through Gateway.</span>
- <span style="color: cyan">Notification proof: poll NotificationsAccessor until the RabbitMQ-created notification contains the registration ID.</span>
- <span style="color: cyan">Real: all backend services, PostgreSQL, and RabbitMQ through Docker Compose.</span>
- <span style="color: cyan">Data handling: every run uses a unique attendee email.</span>
- <span style="color: cyan">Lifecycle: start Docker Compose, run the system test, then stop Docker Compose.</span>

---

## <span style="color: cyan">Test pyramid summary</span>

- <span style="color: cyan">Unit: tested isolated average-rating logic with no infrastructure.</span>
- <span style="color: cyan">Component: tested one complete SchedulingEngine service through HTTP.</span>
- <span style="color: cyan">Integration: tested the real Manager client with the real SchedulingEngine.</span>
- <span style="color: cyan">System: tested the complete registration and notification flow through Docker.</span>

---
