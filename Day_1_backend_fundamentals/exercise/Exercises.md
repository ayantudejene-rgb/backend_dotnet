## EXERCISE 1
A server is a program that waits. Imagine a shop assistant who stands at a counter all day doing nothing until a customer walks up and asks for something. The assistant listens, fetches what was asked for, hands it over, then goes back to waiting. A server does the same: it sits at a numbered "door" on a device, listens for requests, runs some instructions for each one, and sends back exactly one answer. It never starts the conversation; it only replies. If it stops waiting, something has gone wrong.

## EXERCISE 2
METHOD     |  FULL PATH                                                      |   STATUS     | REQUEST BODY
GET        | https://athleera.com/                                           |   200        | No
GET        | https://athleera.com/cdn/shop/files/Hover_Men.png?v=1756997624  |   200        | No
POST       | https://otlp-http-production.shopifysvc.com/v1/metrics          |   200        | Yes  


## EXERCISE 3

Request: GET https://athleera.com/

| Type     |  Header          | What it's doing |
| Request  | Accept           | Tells the server which formats my browser can handle, such as HTML. |
| Request  | Accept-Encoding  | Says my browser can accept compressed responses to save data. |
| Request  | Accept-Language  | Tells the server which language I prefer. |
| Request  | User-Agent       | Identifies my browser and operating system. |
| Response | Content-Type     | Says the body is HTML so the browser knows how to show it. |
| Response | Content-Encoding | Says how the body was compressed so the browser can unpack it. |
| Response | Cache-Control    | Says whether and for how long a copy can be kept. |
| Response | Set-Cookie       | Gives my browser a small cookie to store, like a session or cart ID. |

## EXERCISE 4

```
POST /api/v1/orders HTTP/1.1
Host: api.addiseats.et
Content-Type: application/json
Accept: application/json
Authorization: Bearer eyJhbGciOi...

{
  "restaurantId": 14,
  "area": "Bole",
  "paymentMethod": "telebirr",
  "items": [ { "menuItemId": 7, "qty": 2 } ]
}
```

## EXERCISE 5

|   | Code                      | Justification 
| a | 200 OK                    | A read succeeded and returned the list of restaurants. 
| b | 201 Created               | A POST created a new resource (the order). 
| c | 204 No Content            | The cancel worked and there is nothing to send back. 
| d | 400 Bad Request           | "two" instead of 2 is malformed input from the caller. 
| e | 401 Unauthorized          | The token is no longer valid, so the client must log in again. 
| f | 403 Forbidden             | The courier is identified but not allowed to edit a menu. 
| g | 404 Not Found             | Order 99999 does not exist. 
| h | 500 Internal Server Error | Our own code threw an uncaught exception, so the fault is on the server. 

## EXERCISE 6

API: GitHub REST API

Three things its contract promises:
1. Every endpoint has a documented path and method, for example `GET /users/{username}`.
2. Responses come back as JSON with documented fields.
3. Errors use meaningful status codes, such as 404 for a missing resource and 403 or 429 when rate limited.
