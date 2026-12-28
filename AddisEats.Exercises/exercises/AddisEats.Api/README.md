# AddisEats.Api

## Endpoints

| Method | Path                          | Query Parameters       | Success | Failure |
| GET    | /api/v1/restaurants           | area, page, limit      | 200     | 400 |
| GET    | /api/v1/restaurants/{id}      | —                      | 200     | 404 |
| GET    | /api/v1/restaurants/{id}/menu | category               | 200     | 404 |

Swagger: http://localhost:5278/swagger

## Exercise 6 — Swagger schema before and after

Before (`IActionResult` — no response body schema):

![Before](before schema.png)

After (`ActionResult<RestaurantDto>` — response schema shown):

![After](After.png)


## Route Table

| Method | Path                               | Purpose                                  | Success | Failure codes |
| GET    | /api/v1/restaurants                | List restaurants with filters and paging | 200     | 400           |
| GET    | /api/v1/restaurants/{id:int}       | Get one restaurant by id                 | 200     | 404           |
| GET    | /api/v1/restaurants/{id:int}/menu  | Get the menu for a restaurant            | 200     | 404           |
| GET    | /api/v1/restaurants/by-slug/{slug} | Get one restaurant by slug               | 200     | 404           |
| GET    | /api/v1/orders/{id:int}            | Get one order by id                      | 200     | 404           |
| POST   | /api/v1/orders                     | Create a new order                       | 201     | 404, 422      |
| PATCH  | /api/v1/orders/{id:int}/status     | Update an order's status                 | 200     | 404, 409, 422 |
| DELETE | /api/v1/orders/{id:int}            | Cancel/delete an order                   | 204     | 404, 409      |



## Exercise 2 — Path Segments: Identifier vs Filter

| Path                                      | Segment       | Type | Rule check |
| `/api/v1/restaurants`                     | `restaurants` | Collection resource | Correct |
| `/api/v1/restaurants/{id:int}`            | `{id:int}`    | Identifier | Correct — in path |
| `/api/v1/restaurants/{id:int}/menu`       | `{id:int}`    | Identifier (parent) | Correct — nesting level 2 |
| `/api/v1/restaurants/{id:int}/menu`       | `menu`        | Sub-resource | Correct — owned by restaurant |
| `/api/v1/restaurants/by-slug/{slug}`      | `by-slug`     | Literal selector | Correct — avoids id collision |
| `/api/v1/restaurants/by-slug/{slug}`      | `{slug}`      | Identifier | Correct — in path |
| `/api/v1/restaurants?area=Bole&areas=...` | `area`, `areas`, `maxFeeEtb`, `page`, `limit` | Filter / paging | Correct in query string |
| `/api/v1/orders/{id:int}`                 | `{id:int}` | Identifier | Correct — in path |
| `/api/v1/orders/{id:int}/status`          | `status` | Sub-resource state | Correct — level 2 |


## Day 7 Exercise 3 — Named Verbs in Paths

The only non-CRUD action in this API is authentication (`POST /api/v1/auth/login`).

### Three rewrites

1. **State as a sub-resource (PATCH/POST):**
   `POST /api/v1/sessions`

2. **Event as a resource:**
   `POST /api/v1/auth/token-requests`

3. **Scoped named verb (last resort):**
   `POST /api/v1/auth/login`

### Chosen

`POST /api/v1/auth/login`

**Reason:** Authentication is an action that produces a bearer token rather than a durable CRUD resource, so a scoped named-verb route is the honest, conventional choice.





## Error Catalogue

| Code                    | Status | Message 
| VALIDATION_FAILED       | 400    | One or more fields are missing or malformed.
| UNAUTHORIZED            | 401    | Authentication credentials are missing or invalid. 
| PAYMENT_DECLINED        | 402    | The payment provider declined the charge.|
| FORBIDDEN               | 403    | You do not have permission to perform this action. 
| RESTAURANT_NOT_FOUND    | 404    | The requested restaurant does not exist. 
| ORDER_NOT_FOUND         | 404    | The requested order does not exist. 
| RESTAURANT_CLOSED       | 409    | The restaurant is not accepting orders right now. 
| ORDER_ALREADY_DELIVERED | 409    | A delivered order cannot be changed or cancelled. 
| AMOUNT_INVALID          | 422    | The amount must be greater than zero ETB. 
| RATE_LIMITED            | 429    | Too many requests. Please slow down. 
| INTERNAL_ERROR          | 500    | An unexpected server error occurred. 





## Exercise 5 — Status Codes and Justifications

| Scenario | Status | Justification |
| A search returning no rows | **200 OK** | The request succeeded; an empty collection is a valid result, not a missing resource. |
| Cancelling an order already delivered | **409 Conflict** | The request conflicts with the order's current state (`Delivered`). |
| A request with a negative ETB total | **422 Unprocessable Entity** | The JSON is well-formed but semantically invalid because the amount must be positive. |
| A valid token belonging to a courier attempting to edit a menu | **403 Forbidden** | The caller is authenticated and known, but their role does not permit the action. |



## Exercise 6 

| # | Bad route | Broken rule(s) | Rewritten route |
| 1 | `GET /getRestaurants` | Verb in path | `GET /api/v1/restaurants` |
| 2 | `GET /restaurant` | Singular collection | `GET /api/v1/restaurants` |
| 3 | `GET /getRestaurantById?id=14` | Verb in path; identifier in query | `GET /api/v1/restaurants/14` |
| 4 | `POST /createOrder` | Verb in path | `POST /api/v1/orders` |
| 5 | `POST /updateOrderStatus` | Verb in path; action instead of sub-resource | `PATCH /api/v1/orders/91/status` |
| 6 | `GET /listBoleRestaurants` | Verb in path; filter baked into path | `GET /api/v1/restaurants?area=Bole` |
| 7 | `GET /Menu_Items` | Uppercase/underscore; not lowercase-hyphenated | `GET /api/v1/menu-items` |
| 8 | `GET /orders/91.json` | File extension in path | `GET /api/v1/orders/91` |
| 9 | `DELETE /deleteOrder/91` | Verb in path | `DELETE /api/v1/orders/91` |
| 10 | `GET /restaurants/14/menu/7/reviews/3` | Nesting deeper than two levels | `GET /api/v1/reviews/3` |
| 11 | `POST /cancelOrder?id=91` | Verb in path; action in query | `DELETE /api/v1/orders/91` |
| 12 | `GET /restaurants/?area=Bole` | Trailing slash | `GET /api/v1/restaurants?area=Bole` |

## Exercise 7

1. **Public mobile API for Addis Eats**
   **Choice: REST.** Standard HTTP works with every mobile client and proxy, supports HTTP caching for menu/restaurant reads, and is easy to debug with browser tools or Postman.

2. **Internal service-to-service call (orders ↔ payments)**
   **Choice: gRPC.** Contract-first Protobuf schema, generated clients, binary payload over HTTP/2, and low latency. Acceptable because both services are internal and deployed together.

3. **Dashboard needing six resources on one screen**
   **Choice: GraphQL.** One request fetches exactly the fields needed across all six resources, avoiding multiple REST round trips and over-fetching.

## Exercise 8 

**Decision:** Ignore unknown query parameters.

ASP.NET Core `[FromQuery]` model binding ignores query keys that do not match properties on `RestaurantQuery` by default. Requests like `?area=Bole&foo=bar` filter by `area` and ignore `foo`.



## Exercise 1 — Data Annotations on CreateOrderRequest

`CreateOrderRequest` has `[Required]`, `[Range]`, `[StringLength]`, `[MinLength]` with custom messages on `RestaurantId`, `Area`, `Phone`, and `Items`.

## Exercise 2 — EthiopianMobileAttribute

Valid numbers tested:
- `0911234567` — valid
- `0712345678` — valid
- `+251911234567` — valid
- `+251712345678` — valid

Invalid numbers tested:
- `0811234567` — invalid (starts 08)
- `091123456` — invalid (too short)
- `+251811234567` — invalid (starts 8)
- `12345` — invalid

## Exercise 3 — EtbAmountAttribute

- `480.505` → rejected with `400 VALIDATION_FAILED`
- `480.50` → accepted with `201 Created`

## Exercise 4 — IValidatableObject cross-field rule

Rule: if `IsScheduled` is true, `ScheduledFor` is required.

Why it cannot be a property attribute: a property attribute only receives the single property's value, whereas `IValidatableObject.Validate` receives the whole model and can compare two fields together.

## Exercise 6 — No client total

`TotalEtb` was removed from `CreateOrderRequest`. Attempting to order for 1 ETB by sending `"totalEtb": 1` is ignored by model binding; the server computes the real total from menu prices plus delivery fee.

## Exercise 7 — Exception middleware

`GET /api/v1/diagnostics/boom` returns:

```json
{
  "type": "https://tools.ietf.org/html/rfc9110#section-15.6.1",
  "title": "INTERNAL_ERROR",
  "status": 500,
  "detail": "An unexpected error occurred.",
  "code": "INTERNAL_ERROR",
  "traceId": "0HN..."
}