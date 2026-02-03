# FastAct API — Frontend Integration Guide

Base URL (local): `https://localhost:7xxx` or `http://localhost:5xxx` (see `launchSettings.json`).  
All endpoints return JSON. Use `Content-Type: application/json` for request bodies unless noted.

---

## Quick reference

| Resource | Method | Path | Description |
|----------|--------|------|-------------|
| **Business Centers** | GET | `/api/BusinessCenters` | List business centers |
| | POST | `/api/BusinessCenters` | Create business center |
| | POST | `/api/BusinessCenters/partner` | Add BC as partner |
| | GET | `/api/BusinessCenters/verification-info?bc_id=...` | Get verification info |
| | POST | `/api/BusinessCenters/flow` | Full flow: list → create/add partner → verification |
| | POST | `/api/BusinessCenters/asset/assign` | Assign ad account to user in BC |
| **Advertisers** | POST | `/api/Advertisers` | Create ad account (verified/unverified) |
| | POST | `/api/Advertisers/upload-certificate` | Upload business certificate (multipart) |
| | GET | `/api/Advertisers/info?advertiser_ids=...` | Check approval / get advertiser info |
| | POST | `/api/Advertisers/update` | Update advertiser (name, address) |
| **Users** | GET | `/api/Users/info` | Retrieve current user ID |

---

## 1. Business Centers

### 1.1 List business centers

```http
GET /api/BusinessCenters
```

**Response 200**

```json
[
  {
    "id": "7123456789012345678",
    "name": "My BC",
    "timeZone": "Asia/Dubai",
    "currency": "USD",
    "createdAt": "2025-01-01T00:00:00Z"
  }
]
```

---

### 1.2 Create business center

```http
POST /api/BusinessCenters
Content-Type: application/json
```

**Request body**

```json
{
  "type": "SELF_SERVICE",
  "registered_area": "AE",
  "company_name": "Acme Inc",
  "bc_name": "Acme BC",
  "timezone": "Asia/Dubai",
  "currency": "USD",
  "contact_info": {
    "secondary_industry": "290101",
    "name": "John Doe",
    "email": "john@acme.com",
    "phone": "",
    "phone_region_code": "AE"
  }
}
```

**Required:** `bc_name`, `company_name`, `contact_info.name`, `contact_info.email`.

**Response 201**

```json
{
  "id": "7123456789012345678",
  "name": "Acme BC",
  "timeZone": "Asia/Dubai",
  "currency": "USD",
  "createdAt": "2025-02-02T12:00:00Z"
}
```

---

### 1.3 Add partner (agency BC + advertiser BC)

```http
POST /api/BusinessCenters/partner
Content-Type: application/json
```

**Request body**

```json
{
  "bc_id": "7123456789012345678",
  "partner_id": "7123456789012345679",
  "asset_type": "ADVERTISER",
  "asset_ids": [],
  "advertiser_role": "ADMIN"
}
```

**Required:** `bc_id`, `partner_id`.  
**Response:** 204 No Content on success.

---

### 1.4 Get verification info

```http
GET /api/BusinessCenters/verification-info?bc_id=7123456789012345678&page=1&page_size=50
```

**Query:** `bc_id` required; `page`, `page_size` optional (defaults 1, 50).

**Response 200**

```json
[
  {
    "businessCenterId": "7123456789012345678",
    "verificationStatus": "APPROVED",
    "verifiedAt": null,
    "verificationType": "BUSINESS"
  }
]
```

---

### 1.5 Full flow (create or add partner + verification)

```http
POST /api/BusinessCenters/flow
Content-Type: application/json
```

**Request body:** Same as **1.2 Create business center**.

**Response 200**

```json
{
  "businessCenters": [ { "id": "...", "name": "...", "timeZone": "...", "currency": "...", "createdAt": "..." } ],
  "createdNew": true,
  "addedAsPartner": false,
  "newOrPartnerBusinessCenterId": "7123456789012345678",
  "verificationInfo": [ { "businessCenterId": "...", "verificationStatus": "...", "verificationType": "..." } ]
}
```

---

### 1.6 Assign ad account to user (Assign the Ad account)

```http
POST /api/BusinessCenters/asset/assign
Content-Type: application/json
```

**Request body**

```json
{
  "bc_id": "7123456789012345678",
  "user_id": "7234567890123456789",
  "asset_type": "ADVERTISER",
  "asset_id": "7123456789012345680",
  "advertiser_role": "ADMIN"
}
```

- `user_id`: from **GET /api/Users/info**.
- `asset_id`: Ad Account ID (from create advertiser response).

**Required:** `bc_id`, `user_id`, `asset_id`.  
**Response:** 204 No Content on success.

---

## 2. Advertisers

### 2.1 Create ad account

```http
POST /api/Advertisers
Content-Type: application/json
```

**Request body**

- **Existing qualification:** set `qualification_info.qualification_id`.
- **New verified:** set `qualification_info.promotion_link`, `license_no`, `license_image_id` (use upload-certificate to get `license_image_id`).
- **New unverified:** set only `qualification_info.promotion_link`.

```json
{
  "bc_id": "7123456789012345678",
  "advertiser_info": {
    "name": "My Ad Account",
    "currency": "USD",
    "timezone": "Africa/Casablanca"
  },
  "customer_info": {
    "company": "Acme Inc",
    "industry": 290410,
    "registered_area": "MA"
  },
  "qualification_info": {
    "qualification_id": null,
    "promotion_link": "https://yourwebsite.com",
    "license_no": "XXXX",
    "license_image_id": "djZIWnQ3eWhN..."
  }
}
```

**Required:** `bc_id`, `advertiser_info.name`, `customer_info.company`, and either `qualification_id` or `promotion_link`.

**Response 201**

```json
{
  "advertiserId": "7123456789012345680"
}
```

---

### 2.2 Upload business certificate

```http
POST /api/Advertisers/upload-certificate
Content-Type: multipart/form-data
```

**Form fields**

| Field | Type | Required |
|-------|------|----------|
| `bc_id` | string | Yes |
| `image_file` | file | Yes |

**Example (JavaScript FormData)**

```javascript
const form = new FormData();
form.append('bc_id', '7123456789012345678');
form.append('image_file', fileInput.files[0]);
await fetch('/api/Advertisers/upload-certificate', { method: 'POST', body: form });
```

**Response 200**

```json
{
  "imageId": "djZIWnQ3eWhN..."
}
```

Use `imageId` as `qualification_info.license_image_id` when creating a **new verified** ad account.

---

### 2.3 Check approval / get advertiser info

```http
GET /api/Advertisers/info?advertiser_ids=7123456789012345680&advertiser_ids=7123456789012345681
```

**Query:** `advertiser_ids` — repeat for multiple IDs, or single value.

**Response 200**

```json
[
  {
    "advertiserId": "7123456789012345680",
    "advertiserName": "My Ad Account",
    "status": "ENABLE",
    "approvalStatus": "APPROVED",
    "address": null
  }
]
```

---

### 2.4 Update advertiser (In case of update)

```http
POST /api/Advertisers/update
Content-Type: application/json
```

**Request body**

```json
{
  "advertiser_id": "7123456789012345680",
  "advertiser_name": "Updated Ad Account Name",
  "address": "123 Main St"
}
```

**Required:** `advertiser_id`.  
**Response:** 204 No Content on success.

---

## 3. Users

### 3.1 Retrieve the User ID

```http
GET /api/Users/info
```

Use this before **Assign the Ad account** to get the `user_id` for the current user (user permanent auth code from config).

**Response 200**

```json
{
  "userId": "7234567890123456789",
  "openId": "7234567890123456789",
  "displayName": "John Doe"
}
```

Use `userId` in **POST /api/BusinessCenters/asset/assign** as `user_id`.

---

## 4. Typical flows for FE

### Flow A: Create BC → Create ad account → Get user → Assign ad account → Check approval

1. `POST /api/BusinessCenters` (or `POST /api/BusinessCenters/flow`) → get `id` (bc_id).
2. Optionally `POST /api/Advertisers/upload-certificate` (bc_id + image) → get `imageId`.
3. `POST /api/Advertisers` (bc_id, advertiser_info, customer_info, qualification_info; use imageId for license_image_id if verified) → get `advertiserId`.
4. `GET /api/Users/info` → get `userId`.
5. `POST /api/BusinessCenters/asset/assign` (bc_id, user_id, asset_id = advertiserId, asset_type = "ADVERTISER", advertiser_role = "ADMIN").
6. `GET /api/Advertisers/info?advertiser_ids=<advertiserId>` → check `approvalStatus`.

### Flow B: Update advertiser after creation

1. `POST /api/Advertisers/update` with `advertiser_id`, `advertiser_name`, `address`.

---

## 5. Error handling

- **400 Bad Request:** Validation or TikTok API error. Response body is plain text or JSON with error message.
- **204 No Content:** Success for create (partner add, asset assign, advertiser update) with no body.

Always check `response.ok` and handle non-2xx; parse error message from body for user-facing messages.

---

## 6. CORS and base URL

- Configure CORS in the backend if the frontend runs on a different origin (e.g. `localhost:3000`).
- Use environment variable or config for API base URL (e.g. `VITE_API_BASE` or `REACT_APP_API_BASE`).

Example base URL in frontend:

```javascript
const API_BASE = import.meta.env?.VITE_API_BASE ?? 'https://localhost:7001';
fetch(`${API_BASE}/api/BusinessCenters`);
```

---

## 7. OpenAPI / Swagger

When running in Development, Swagger UI is available at:

- `https://localhost:7xxx/swagger` (or your app URL + `/swagger`)

Use it to try all endpoints and see exact request/response schemas.
