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