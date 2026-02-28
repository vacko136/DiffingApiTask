# Diff API

A simple .NET Web API to compare binary data (Base64-encoded) on a per-ID basis, showing differences by **offsets and lengths**. Includes logging, exception handling, and unit/integration tests.

---

## ? Features

- Store **left and right binary data** in-memory.  
- Compare data via `/v1/diff/{id}` endpoint.  
- Returns:
  - `Equals` – if data is identical.  
  - `SizeDoNotMatch` – if lengths differ.  
  - `ContentDoNotMatch` – if same size but different content, including offsets + lengths of differences.  
- Handles invalid or missing input gracefully:
  - `404 Not Found` – if one side is missing.  
  - `400 Bad Request` – if data is null or invalid Base64.  
- Logs all operations and diff segments (Debug level).  

---

## ?? Run

```bash
dotnet run
```

The API runs on the default **https://localhost:7233** (Swagger UI available at `/swagger/index.html`).  

---

## ?? Endpoints

### PUT /v1/diff/{id}/left
Store left-side data for a given ID.  

**Request Body:**

```json
{
  "data": "AAAAAA=="
}
```

---

### PUT /v1/diff/{id}/right
Store right-side data for a given ID.  

**Request Body:**

```json
{
  "data": "AAAAAA=="
}
```

---

### GET /v1/diff/{id}
Compare left and right data.  

**Response Examples:**

**Equal data:**

```json
{
  "diffResultType": "Equals",
  "diffs": null
}
```

**Size mismatch:**

```json
{
  "diffResultType": "SizeDoNotMatch"
}
```

**Content mismatch:**

```json
{
  "diffResultType": "ContentDoNotMatch",
  "diffs": [
    { "offset": 0, "length": 1 },
    { "offset": 2, "length": 2 }
  ]
}
```

---

## ?? Assumptions

- Data is stored **in-memory**; not persisted.  
- Input data **must be Base64-encoded**.  
- Returns `404` if **only one side is set**.  
- Returns `400` if **input is null or invalid Base64**.  
- Diffs are returned as **offset + length** only.  

---

## ?? Usage Example

A full flow using `curl`:

```bash
# Set LEFT data
curl -X PUT https://localhost:7233/v1/diff/1/left \
     -H "Content-Type: application/json" \
     -d '{"data":"AAAAAA=="}'

# Set RIGHT data
curl -X PUT https://localhost:7233/v1/diff/1/right \
     -H "Content-Type: application/json" \
     -d '{"data":"AQABAQ=="}'

# Get diff
curl https://localhost:7233/v1/diff/1
```

**Expected Response:**

```json
{
  "diffResultType": "ContentDoNotMatch",
  "diffs": [
    { "offset": 0, "length": 1 },
    { "offset": 2, "length": 2 }
  ]
}
```

---

## ?? Tests

Run all unit and integration tests:

```bash
dotnet test
```

- **Unit tests** cover `DiffService` logic with `NullLogger`.  
- **Integration tests** cover API endpoints and verify logs, including exact diff offsets.  

---

## ?? Logging

- Logs all API operations at **Information level**.  
- Logs each **diff segment** at **Debug level**.  
- Can be captured in tests via `TestLoggerProvider`.

