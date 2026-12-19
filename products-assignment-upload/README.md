# Products Assignment

```
backend/    .NET 8 Web API + tests      → open backend/Assignment.sln in Visual Studio
frontend/   React front end             → open the frontend folder in VS Code
docs/       Architecture diagram
```

## Backend (`backend/`)

```
src/Products.Api/
  Program.cs                        Endpoints
  Models/Product.cs                 Product + create request (with validation)
  Data/InMemoryProductRepository.cs Stores products in memory
  Security/ApiKeyFilter.cs          Secures endpoints with an API key
tests/Products.Tests/
  Unit/                             Validation and repository tests
  Integration/                      Calls the real API over HTTP
```

| Method | URL | Secured | Description |
|---|---|---|---|
| GET | `/health` | No | Returns `OK` |
| POST | `/api/products` | Yes | Create a product |
| GET | `/api/products` | Yes | List all products (JSON) |
| GET | `/api/products?colour=red` | Yes | List products of one colour |

Secured endpoints need the header `X-Api-Key`. In development the key is `dev-api-key`
(set in `appsettings.Development.json`). In production, set the `ApiKey` setting from an environment
variable or secret store instead of a file.

Create request body:

```json
{ "name": "Shoe", "colour": "Red", "price": 49.99 }
```

**Run:** press F5 in Visual Studio, or from the `backend` folder:

```powershell
dotnet run --project src/Products.Api
```

The API listens on http://localhost:5080. To try the endpoints, open `src/Products.Api/Products.Api.http`
in Visual Studio and click **Send request** above any request.

**Test:** Test Explorer in Visual Studio, or from the `backend` folder:

```powershell
dotnet test
```

## Frontend (`frontend/`)

Start the backend first. Then, in the VS Code terminal in the `frontend` folder:

```powershell
npm install
```

```powershell
npm run dev
```

Open http://localhost:5173. The dev server forwards `/api` calls to the backend on port 5080.
