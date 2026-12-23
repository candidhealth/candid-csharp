# Reference
## Auth Default
<details><summary><code>client.Auth.Default.<a href="/src/Candid.Net/Auth/Default/DefaultClient.cs">GetTokenAsync</a>(AuthGetTokenRequest { ... }) -> WithRawResponseTask&lt;AuthGetTokenResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

<Callout intent="info">
Candid Health SDKs automatically handle authentication workflows after configuring them with the `client_id` and
`client_secret`.
</Callout>

Candid Health utilizes the [OAuth 2.0 bearer token authentication scheme](https://developer.mozilla.org/en-US/docs/Web/HTTP/Authentication) in our auth flow. You obtain the bearer token for all
subsequent API requests via the `/auth/v2/token` endpoint defined below, which requires you to provide your `client_id` and `client_secret`. Your `client_id` and `client_secret` can be [generated](https://support.joincandidhealth.com/hc/en-us/articles/23065219476244--Generating-Candid-API-Keys) from the "Users & Credentials" tab by your org admin.

The `/auth/v2/token` endpoint accepts both `Content-Type: application/json` and `Content-Type: application/x-www-form-urlencoded`. The request body should contain the `client_id` and `client_secret` as follows:

```json
{
  "client_id": "YOUR_CLIENT_ID",
  "client_secret": "YOUR_CLIENT_SECRET"
}
```
or as URL-encoded form data:

```
client_id=YOUR_CLIENT_ID&client_secret=YOUR_CLIENT_SECRET
```

The bearer token is a signed [JWT](https://jwt.io/). The public key for the JWT can be found [here](https://candidhealth.auth0.com/pem) for any verification workflows.

The bearer token should be provided in the `Authorization` header for all subsequent API calls.

<Callout intent="warning">
The bearer token expires 5 hours after it has been created. After it has expired, the client will receive an "HTTP 401
Unauthorized" error, at which point the client should generate a new token. It is important that tokens be reused between
requests; if the client attempts to generate a token too often, it will be rate-limited and will receive an `HTTP 429 Too Many Requests` error.
</Callout>
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Auth.Default.GetTokenAsync(
    new AuthGetTokenRequest { ClientId = "YOUR_CLIENT_ID", ClientSecret = "YOUR_CLIENT_SECRET" }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `AuthGetTokenRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## BillingNotes V2
<details><summary><code>client.BillingNotes.V2.<a href="/src/Candid.Net/BillingNotes/V2/V2Client.cs">CreateAsync</a>(StandaloneBillingNoteCreate { ... }) -> WithRawResponseTask&lt;BillingNote&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.BillingNotes.V2.CreateAsync(
    new StandaloneBillingNoteCreate
    {
        EncounterId = "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
        Text = "text",
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `StandaloneBillingNoteCreate` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.BillingNotes.V2.<a href="/src/Candid.Net/BillingNotes/V2/V2Client.cs">DeleteAsync</a>(billingNoteId) -> WithRawResponseTask</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.BillingNotes.V2.DeleteAsync("d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**billingNoteId:** `string` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.BillingNotes.V2.<a href="/src/Candid.Net/BillingNotes/V2/V2Client.cs">UpdateAsync</a>(billingNoteId, BillingNoteUpdate { ... }) -> WithRawResponseTask&lt;BillingNote&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.BillingNotes.V2.UpdateAsync(
    "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
    new BillingNoteUpdate { Text = "text" }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**billingNoteId:** `string` 
    
</dd>
</dl>

<dl>
<dd>

**request:** `BillingNoteUpdate` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## ChargeCaptureBundles V1
<details><summary><code>client.ChargeCaptureBundles.V1.<a href="/src/Candid.Net/ChargeCaptureBundles/V1/V1Client.cs">GetAsync</a>(chargeCaptureClaimCreationId) -> WithRawResponseTask&lt;ChargeCaptureClaimCreation&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.ChargeCaptureBundles.V1.GetAsync("d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**chargeCaptureClaimCreationId:** `string` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.ChargeCaptureBundles.V1.<a href="/src/Candid.Net/ChargeCaptureBundles/V1/V1Client.cs">GetSummaryAsync</a>() -> WithRawResponseTask&lt;ChargeCaptureClaimCreationSummary&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.ChargeCaptureBundles.V1.GetSummaryAsync();
```
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.ChargeCaptureBundles.V1.<a href="/src/Candid.Net/ChargeCaptureBundles/V1/V1Client.cs">ResolveChargeCreationErrorAsync</a>(chargeCaptureBundleErrorId, ChargeCaptureBundleErrorResolution { ... }) -> WithRawResponseTask</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.ChargeCaptureBundles.V1.ResolveChargeCreationErrorAsync(
    "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
    new ChargeCaptureBundleErrorResolution()
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**chargeCaptureBundleErrorId:** `string` 
    
</dd>
</dl>

<dl>
<dd>

**request:** `ChargeCaptureBundleErrorResolution` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.ChargeCaptureBundles.V1.<a href="/src/Candid.Net/ChargeCaptureBundles/V1/V1Client.cs">GetAllAsync</a>(GetAllChargeCaptureClaimCreationsRequest { ... }) -> WithRawResponseTask&lt;ChargeCaptureClaimCreationPage&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.ChargeCaptureBundles.V1.GetAllAsync(new GetAllChargeCaptureClaimCreationsRequest());
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `GetAllChargeCaptureClaimCreationsRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## ChargeCapture V1
<details><summary><code>client.ChargeCapture.V1.<a href="/src/Candid.Net/ChargeCapture/V1/V1Client.cs">CreateAsync</a>(CreateChargeCaptureRequest { ... }) -> WithRawResponseTask&lt;ChargeCapture&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.ChargeCapture.V1.CreateAsync(
    new CreateChargeCaptureRequest
    {
        Data = new ChargeCaptureData(),
        ChargeExternalId = "charge_external_id",
        PatientExternalId = "patient_external_id",
        Status = ChargeCaptureStatus.Planned,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `CreateChargeCaptureRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.ChargeCapture.V1.<a href="/src/Candid.Net/ChargeCapture/V1/V1Client.cs">CreateFromPreEncounterPatientAsync</a>(CreateChargeCaptureFromPreEncounterRequest { ... }) -> WithRawResponseTask&lt;ChargeCapture&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Create a Charge Capture from a pre-encounter patient and appointment. This endpoint is intended to be used by consumers who are managing
patients and appointments in the pre-encounter service and is currently under development. Consumers who are not taking advantage
of the pre-encounter service should use the standard create endpoint.

At encounter creation time, information from the provided patient and appointment objects will be populated
where applicable. In particular, the following fields are populated from the patient and appointment objects:
  - Patient
  - Referring Provider
  - Subscriber Primary
  - Subscriber Secondary
  - Referral Number
  - Responsible Party
  - Guarantor

Note that these fields should not be populated in the ChargeCaptureData property of this endpoint, as they will be overwritten at encounter creation time.

Utilizing this endpoint opts you into automatic updating of the encounter when the patient or appointment is updated, assuming the
encounter has not already been submitted or adjudicated.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.ChargeCapture.V1.CreateFromPreEncounterPatientAsync(
    new CreateChargeCaptureFromPreEncounterRequest
    {
        Data = new ChargeCaptureData(),
        ChargeExternalId = "charge_external_id",
        PreEncounterPatientId = "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
        PreEncounterAppointmentIds = new List<string>()
        {
            "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
            "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
        },
        Status = ChargeCaptureStatus.Planned,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `CreateChargeCaptureFromPreEncounterRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.ChargeCapture.V1.<a href="/src/Candid.Net/ChargeCapture/V1/V1Client.cs">UpdatePostBilledChangesAsync</a>(ChargeCapturePostBilledChangeUpdate { ... }) -> WithRawResponseTask&lt;IEnumerable&lt;ChargeCapturePostBilledChange&gt;&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.ChargeCapture.V1.UpdatePostBilledChangesAsync(
    new ChargeCapturePostBilledChangeUpdate
    {
        ChargeCaptureChangeIds = new List<string>()
        {
            "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
            "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
        },
        Resolved = true,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `ChargeCapturePostBilledChangeUpdate` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.ChargeCapture.V1.<a href="/src/Candid.Net/ChargeCapture/V1/V1Client.cs">UpdateAsync</a>(chargeCaptureId, ChargeCaptureUpdate { ... }) -> WithRawResponseTask&lt;ChargeCapture&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.ChargeCapture.V1.UpdateAsync(
    "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
    new ChargeCaptureUpdate()
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**chargeCaptureId:** `string` 
    
</dd>
</dl>

<dl>
<dd>

**request:** `ChargeCaptureUpdate` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.ChargeCapture.V1.<a href="/src/Candid.Net/ChargeCapture/V1/V1Client.cs">GetAsync</a>(chargeCaptureId) -> WithRawResponseTask&lt;ChargeCapture&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.ChargeCapture.V1.GetAsync("d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**chargeCaptureId:** `string` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.ChargeCapture.V1.<a href="/src/Candid.Net/ChargeCapture/V1/V1Client.cs">GetAllAsync</a>(GetAllChargeCapturesRequest { ... }) -> WithRawResponseTask&lt;ChargeCapturePage&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.ChargeCapture.V1.GetAllAsync(new GetAllChargeCapturesRequest());
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `GetAllChargeCapturesRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.ChargeCapture.V1.<a href="/src/Candid.Net/ChargeCapture/V1/V1Client.cs">FindByMetadataAsync</a>(FindByMetadataRequest { ... }) -> WithRawResponseTask&lt;ChargeCapturePage&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.ChargeCapture.V1.FindByMetadataAsync(
    new FindByMetadataRequest
    {
        Metadata = new List<SchemaInstance>()
        {
            new SchemaInstance
            {
                SchemaId = "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
                Content = new Dictionary<string, object?>()
                {
                    {
                        "content",
                        new Dictionary<object, object?>() { { "key", "value" } }
                    },
                },
            },
            new SchemaInstance
            {
                SchemaId = "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
                Content = new Dictionary<string, object?>()
                {
                    {
                        "content",
                        new Dictionary<object, object?>() { { "key", "value" } }
                    },
                },
            },
        },
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `FindByMetadataRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## ChargeEntry V1
<details><summary><code>client.ChargeEntry.V1.<a href="/src/Candid.Net/ChargeEntry/V1/V1Client.cs">CreateAsync</a>(CreateChargeEntryRequest { ... }) -> WithRawResponseTask&lt;ChargeEntry&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.ChargeEntry.V1.CreateAsync(
    new CreateChargeEntryRequest
    {
        Data = new ChargeEntryData(),
        ChargeExternalId = "charge_external_id",
        PatientExternalId = "patient_external_id",
        Status = ChargeEntryStatus.Planned,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `CreateChargeEntryRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.ChargeEntry.V1.<a href="/src/Candid.Net/ChargeEntry/V1/V1Client.cs">CreateFromPreEncounterPatientAsync</a>(CreateChargeEntryFromPreEncounterRequest { ... }) -> WithRawResponseTask&lt;ChargeEntry&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Create a Charge Entry from a pre-encounter patient and appointment. This endpoint is intended to be used by consumers who are managing
patients and appointments in the pre-encounter service. Consumers who are not taking advantage
of the pre-encounter service should use the standard create endpoint.

At encounter creation time, information from the provided patient and appointment objects will be populated
where applicable. In particular, the following fields are populated from the patient and appointment objects:
  - Patient
  - Referring Provider
  - Subscriber Primary
  - Subscriber Secondary
  - Referral Number
  - Responsible Party
  - Guarantor

Note that these fields should not be populated in the ChargeEntryData property of this endpoint, as they will be overwritten at encounter creation time.

Utilizing this endpoint opts you into automatic updating of the encounter when the patient or appointment is updated, assuming the
encounter has not already been submitted or adjudicated.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.ChargeEntry.V1.CreateFromPreEncounterPatientAsync(
    new CreateChargeEntryFromPreEncounterRequest
    {
        Data = new ChargeEntryData(),
        ChargeExternalId = "charge_external_id",
        PreEncounterPatientId = "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
        PreEncounterAppointmentIds = new List<string>()
        {
            "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
            "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
        },
        Status = ChargeEntryStatus.Planned,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `CreateChargeEntryFromPreEncounterRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.ChargeEntry.V1.<a href="/src/Candid.Net/ChargeEntry/V1/V1Client.cs">UpdateAsync</a>(chargeEntryId, ChargeEntryUpdate { ... }) -> WithRawResponseTask&lt;ChargeEntry&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Update a Charge Entry. The status of a Charge Entry cannot be changed through this endpoint; use set_status instead.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.ChargeEntry.V1.UpdateAsync(
    "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
    new ChargeEntryUpdate()
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**chargeEntryId:** `string` 
    
</dd>
</dl>

<dl>
<dd>

**request:** `ChargeEntryUpdate` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.ChargeEntry.V1.<a href="/src/Candid.Net/ChargeEntry/V1/V1Client.cs">SetStatusAsync</a>(chargeEntryId, SetChargeEntryStatusRequest { ... }) -> WithRawResponseTask&lt;ChargeEntry&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Set the status of a Charge Entry. Only Charge Entries in the billable status are eligible to become claims.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.ChargeEntry.V1.SetStatusAsync(
    "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
    new SetChargeEntryStatusRequest { Status = ChargeEntryStatus.Planned }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**chargeEntryId:** `string` 
    
</dd>
</dl>

<dl>
<dd>

**request:** `SetChargeEntryStatusRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.ChargeEntry.V1.<a href="/src/Candid.Net/ChargeEntry/V1/V1Client.cs">GetAsync</a>(chargeEntryId) -> WithRawResponseTask&lt;ChargeEntry&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.ChargeEntry.V1.GetAsync("d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**chargeEntryId:** `string` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.ChargeEntry.V1.<a href="/src/Candid.Net/ChargeEntry/V1/V1Client.cs">GetAllAsync</a>(GetAllChargeEntriesRequest { ... }) -> WithRawResponseTask&lt;ChargeEntryPage&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.ChargeEntry.V1.GetAllAsync(new GetAllChargeEntriesRequest());
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `GetAllChargeEntriesRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.ChargeEntry.V1.<a href="/src/Candid.Net/ChargeEntry/V1/V1Client.cs">FindByMetadataAsync</a>(FindChargeEntriesByMetadataRequest { ... }) -> WithRawResponseTask&lt;ChargeEntryPage&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.ChargeEntry.V1.FindByMetadataAsync(
    new FindChargeEntriesByMetadataRequest
    {
        Metadata = new List<SchemaInstance>()
        {
            new SchemaInstance
            {
                SchemaId = "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
                Content = new Dictionary<string, object?>()
                {
                    {
                        "content",
                        new Dictionary<object, object?>() { { "key", "value" } }
                    },
                },
            },
            new SchemaInstance
            {
                SchemaId = "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
                Content = new Dictionary<string, object?>()
                {
                    {
                        "content",
                        new Dictionary<object, object?>() { { "key", "value" } }
                    },
                },
            },
        },
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `FindChargeEntriesByMetadataRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Contracts V2
<details><summary><code>client.Contracts.V2.<a href="/src/Candid.Net/Contracts/V2/V2Client.cs">GetAsync</a>(contractId, GetContractRequest { ... }) -> WithRawResponseTask&lt;ContractWithProviders&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

This API provides access to Professional Contracts. For Professional and Institutional Contracts use Contracts V3.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Contracts.V2.GetAsync(
    "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
    new GetContractRequest()
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**contractId:** `string` 
    
</dd>
</dl>

<dl>
<dd>

**request:** `GetContractRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Contracts.V2.<a href="/src/Candid.Net/Contracts/V2/V2Client.cs">GetMultiAsync</a>(GetMultiContractsRequest { ... }) -> WithRawResponseTask&lt;ContractsPage&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

This API provides access to Professional Contracts. For Professional and Institutional Contracts use Contracts V3.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Contracts.V2.GetMultiAsync(
    new global::Candid.Net.Contracts.V2.GetMultiContractsRequest()
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `GetMultiContractsRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Contracts.V2.<a href="/src/Candid.Net/Contracts/V2/V2Client.cs">CreateAsync</a>(ContractCreate { ... }) -> WithRawResponseTask&lt;ContractWithProviders&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Creates a new contract within the user's current organization
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Contracts.V2.CreateAsync(
    new global::Candid.Net.Contracts.V2.ContractCreate
    {
        ContractingProviderId = "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
        RenderingProviderIds = new HashSet<string>() { "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32" },
        PayerUuid = "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
        EffectiveDate = "effective_date",
        Regions = new Regions(
            new Regions.States(
                new RegionStates
                {
                    States = new List<State>() { State.Aa, State.Aa },
                }
            )
        ),
        CommercialInsuranceTypes = new InsuranceTypes(new InsuranceTypes.AllApply()),
        MedicareInsuranceTypes = new InsuranceTypes(new InsuranceTypes.AllApply()),
        MedicaidInsuranceTypes = new InsuranceTypes(new InsuranceTypes.AllApply()),
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `ContractCreate` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Contracts.V2.<a href="/src/Candid.Net/Contracts/V2/V2Client.cs">DeleteAsync</a>(contractId) -> WithRawResponseTask</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Contracts.V2.DeleteAsync("d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**contractId:** `string` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Contracts.V2.<a href="/src/Candid.Net/Contracts/V2/V2Client.cs">UpdateAsync</a>(contractId, ContractUpdate { ... }) -> WithRawResponseTask&lt;ContractWithProviders&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Contracts.V2.UpdateAsync(
    "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
    new global::Candid.Net.Contracts.V2.ContractUpdate()
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**contractId:** `string` 
    
</dd>
</dl>

<dl>
<dd>

**request:** `ContractUpdate` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Contracts V3
<details><summary><code>client.Contracts.V3.<a href="/src/Candid.Net/Contracts/V3/V3Client.cs">GetAsync</a>(contractId) -> WithRawResponseTask&lt;ContractWithProvidersUnion&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Contracts.V3.GetAsync("d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**contractId:** `string` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Contracts.V3.<a href="/src/Candid.Net/Contracts/V3/V3Client.cs">GetMultiAsync</a>(GetMultiContractsRequest { ... }) -> WithRawResponseTask&lt;ContractsPage&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Contracts.V3.GetMultiAsync(
    new global::Candid.Net.Contracts.V3.GetMultiContractsRequest()
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `GetMultiContractsRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Contracts.V3.<a href="/src/Candid.Net/Contracts/V3/V3Client.cs">CreateAsync</a>(ContractCreateUnion { ... }) -> WithRawResponseTask&lt;ContractWithProvidersUnion&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Creates a new contract within the user's current organization
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Contracts.V3.CreateAsync(
    new global::Candid.Net.Contracts.V3.ContractCreateUnion(
        new global::Candid.Net.Contracts.V3.ContractCreateUnion.Professional(
            new global::Candid.Net.Contracts.V3.ProfessionalContractCreate
            {
                RenderingProviderIds = new HashSet<string>()
                {
                    "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
                },
                ContractType = global::Candid.Net.Contracts.V3.ContractType.Professional,
                ContractingProviderId = "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
                PayerUuid = "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
                EffectiveDate = "effective_date",
                Regions = new Regions(
                    new Regions.States(
                        new RegionStates
                        {
                            States = new List<State>() { State.Aa, State.Aa },
                        }
                    )
                ),
                CommercialInsuranceTypes = new InsuranceTypes(new InsuranceTypes.AllApply()),
                MedicareInsuranceTypes = new InsuranceTypes(new InsuranceTypes.AllApply()),
                MedicaidInsuranceTypes = new InsuranceTypes(new InsuranceTypes.AllApply()),
            }
        )
    )
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `ContractCreateUnion` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Contracts.V3.<a href="/src/Candid.Net/Contracts/V3/V3Client.cs">DeleteAsync</a>(contractId) -> WithRawResponseTask</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Contracts.V3.DeleteAsync("d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**contractId:** `string` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Contracts.V3.<a href="/src/Candid.Net/Contracts/V3/V3Client.cs">UpdateAsync</a>(contractId, ContractUpdateUnion { ... }) -> WithRawResponseTask&lt;ContractWithProvidersUnion&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Contracts.V3.UpdateAsync(
    "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
    new global::Candid.Net.Contracts.V3.ContractUpdateUnion(
        new global::Candid.Net.Contracts.V3.ContractUpdateUnion.Professional(
            new global::Candid.Net.Contracts.V3.ProfessionalContractUpdate()
        )
    )
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**contractId:** `string` 
    
</dd>
</dl>

<dl>
<dd>

**request:** `ContractUpdateUnion` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Contracts.V3.<a href="/src/Candid.Net/Contracts/V3/V3Client.cs">GetContractProvidersAsync</a>(contractId, GetContractProvidersRequest { ... }) -> WithRawResponseTask&lt;ContractProvidersPage&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Contracts.V3.GetContractProvidersAsync(
    "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
    new global::Candid.Net.Contracts.V3.GetContractProvidersRequest()
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**contractId:** `string` 
    
</dd>
</dl>

<dl>
<dd>

**request:** `GetContractProvidersRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Contracts.V3.<a href="/src/Candid.Net/Contracts/V3/V3Client.cs">GetContractProviderCredentialingSpansAsync</a>(contractId, GetContractProviderCredentialingSpansRequest { ... }) -> WithRawResponseTask&lt;ContractProviderCredentialingPage&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Returns rendering providers linked to a contract with their credentialing spans, scoped to the contract's contracting provider and payer. Providers with no matching spans are included with an empty list.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Contracts.V3.GetContractProviderCredentialingSpansAsync(
    "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
    new GetContractProviderCredentialingSpansRequest()
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**contractId:** `string` 
    
</dd>
</dl>

<dl>
<dd>

**request:** `GetContractProviderCredentialingSpansRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Contracts.V3.<a href="/src/Candid.Net/Contracts/V3/V3Client.cs">AddContractProvidersAsync</a>(contractId, AddContractProvidersRequest { ... }) -> WithRawResponseTask&lt;AddContractProvidersResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Appends a list of rendering provider IDs to the contract. Provider IDs already on the contract are silently ignored.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Contracts.V3.AddContractProvidersAsync(
    "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
    new global::Candid.Net.Contracts.V3.AddContractProvidersRequest
    {
        RenderingProviderIds = new HashSet<string>() { "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32" },
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**contractId:** `string` 
    
</dd>
</dl>

<dl>
<dd>

**request:** `AddContractProvidersRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Contracts.V3.<a href="/src/Candid.Net/Contracts/V3/V3Client.cs">RemoveContractProvidersAsync</a>(contractId, RemoveContractProvidersRequest { ... }) -> WithRawResponseTask&lt;ContractProviderCount&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Removes the specified rendering provider IDs from the contract. Returns a 404 if any of the provided IDs are not currently in the contract.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Contracts.V3.RemoveContractProvidersAsync(
    "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
    new global::Candid.Net.Contracts.V3.RemoveContractProvidersRequest
    {
        RenderingProviderIds = new HashSet<string>() { "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32" },
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**contractId:** `string` 
    
</dd>
</dl>

<dl>
<dd>

**request:** `RemoveContractProvidersRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Contracts.V3.<a href="/src/Candid.Net/Contracts/V3/V3Client.cs">CreateContractServiceFacilityAsync</a>(contractId, ContractServiceFacilityCreate { ... }) -> WithRawResponseTask&lt;ContractServiceFacility&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Contracts.V3.CreateContractServiceFacilityAsync(
    "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
    new global::Candid.Net.Contracts.V3.ContractServiceFacilityCreate
    {
        ServiceFacilityId = "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
        ProviderIds = new HashSet<string>() { "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32" },
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**contractId:** `string` 
    
</dd>
</dl>

<dl>
<dd>

**request:** `ContractServiceFacilityCreate` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Contracts.V3.<a href="/src/Candid.Net/Contracts/V3/V3Client.cs">UpdateContractServiceFacilityAsync</a>(contractId, contractServiceFacilityId, ContractServiceFacilityUpdate { ... }) -> WithRawResponseTask&lt;ContractServiceFacility&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Contracts.V3.UpdateContractServiceFacilityAsync(
    "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
    "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
    new global::Candid.Net.Contracts.V3.ContractServiceFacilityUpdate()
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**contractId:** `string` 
    
</dd>
</dl>

<dl>
<dd>

**contractServiceFacilityId:** `string` 
    
</dd>
</dl>

<dl>
<dd>

**request:** `ContractServiceFacilityUpdate` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Contracts V4
<details><summary><code>client.Contracts.V4.<a href="/src/Candid.Net/Contracts/V4/V4Client.cs">GetAsync</a>(contractId) -> WithRawResponseTask&lt;ContractWithProvidersUnion&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Contracts.V4.GetAsync("d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**contractId:** `string` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Contracts.V4.<a href="/src/Candid.Net/Contracts/V4/V4Client.cs">GetMultiAsync</a>(GetMultiContractsRequest { ... }) -> WithRawResponseTask&lt;ContractsPage&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Contracts.V4.GetMultiAsync(
    new global::Candid.Net.Contracts.V4.GetMultiContractsRequest()
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `GetMultiContractsRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Contracts.V4.<a href="/src/Candid.Net/Contracts/V4/V4Client.cs">CreateAsync</a>(ContractCreateUnion { ... }) -> WithRawResponseTask&lt;ContractWithProvidersUnion&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Creates a new contract within the user's current organization
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Contracts.V4.CreateAsync(
    new global::Candid.Net.Contracts.V4.ContractCreateUnion(
        new global::Candid.Net.Contracts.V4.ContractCreateUnion.Professional(
            new global::Candid.Net.Contracts.V4.ProfessionalContractCreate
            {
                ContractType = global::Candid.Net.Contracts.V4.ContractType.Professional,
                ContractingProviderId = "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
                ContractPayer = new ContractCreatePayer(
                    new global::Candid.Net.Contracts.V4.ContractCreatePayer.PayerUuid(
                        "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32"
                    )
                ),
                EffectiveDate = "effective_date",
                Regions = new Regions(
                    new Regions.States(
                        new RegionStates
                        {
                            States = new List<State>() { State.Aa, State.Aa },
                        }
                    )
                ),
                CommercialInsuranceTypes = new InsuranceTypes(new InsuranceTypes.AllApply()),
                MedicareInsuranceTypes = new InsuranceTypes(new InsuranceTypes.AllApply()),
                MedicaidInsuranceTypes = new InsuranceTypes(new InsuranceTypes.AllApply()),
            }
        )
    )
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `ContractCreateUnion` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Contracts.V4.<a href="/src/Candid.Net/Contracts/V4/V4Client.cs">DeleteAsync</a>(contractId) -> WithRawResponseTask</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Contracts.V4.DeleteAsync("d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**contractId:** `string` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Contracts.V4.<a href="/src/Candid.Net/Contracts/V4/V4Client.cs">UpdateAsync</a>(contractId, ContractUpdateUnion { ... }) -> WithRawResponseTask&lt;ContractWithProvidersUnion&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Contracts.V4.UpdateAsync(
    "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
    new global::Candid.Net.Contracts.V4.ContractUpdateUnion(
        new global::Candid.Net.Contracts.V4.ContractUpdateUnion.Professional(
            new global::Candid.Net.Contracts.V4.ProfessionalContractUpdate()
        )
    )
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**contractId:** `string` 
    
</dd>
</dl>

<dl>
<dd>

**request:** `ContractUpdateUnion` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Contracts.V4.<a href="/src/Candid.Net/Contracts/V4/V4Client.cs">GetContractProvidersAsync</a>(contractId, GetContractProvidersRequest { ... }) -> WithRawResponseTask&lt;ContractProvidersPage&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Contracts.V4.GetContractProvidersAsync(
    "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
    new global::Candid.Net.Contracts.V4.GetContractProvidersRequest()
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**contractId:** `string` 
    
</dd>
</dl>

<dl>
<dd>

**request:** `GetContractProvidersRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Contracts.V4.<a href="/src/Candid.Net/Contracts/V4/V4Client.cs">AddContractProvidersAsync</a>(contractId, AddContractProvidersRequest { ... }) -> WithRawResponseTask&lt;AddContractProvidersResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Appends a list of rendering provider IDs to the contract. Provider IDs already on the contract are silently ignored.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Contracts.V4.AddContractProvidersAsync(
    "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
    new global::Candid.Net.Contracts.V4.AddContractProvidersRequest
    {
        RenderingProviderIds = new HashSet<string>() { "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32" },
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**contractId:** `string` 
    
</dd>
</dl>

<dl>
<dd>

**request:** `AddContractProvidersRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Contracts.V4.<a href="/src/Candid.Net/Contracts/V4/V4Client.cs">RemoveContractProvidersAsync</a>(contractId, RemoveContractProvidersRequest { ... }) -> WithRawResponseTask&lt;ContractProviderCount&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Removes the specified rendering provider IDs from the contract. Returns a 404 if any of the provided IDs are not currently in the contract.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Contracts.V4.RemoveContractProvidersAsync(
    "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
    new global::Candid.Net.Contracts.V4.RemoveContractProvidersRequest
    {
        RenderingProviderIds = new HashSet<string>() { "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32" },
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**contractId:** `string` 
    
</dd>
</dl>

<dl>
<dd>

**request:** `RemoveContractProvidersRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Contracts.V4.<a href="/src/Candid.Net/Contracts/V4/V4Client.cs">CreateContractServiceFacilityAsync</a>(contractId, ContractServiceFacilityCreate { ... }) -> WithRawResponseTask&lt;ContractServiceFacility&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Contracts.V4.CreateContractServiceFacilityAsync(
    "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
    new global::Candid.Net.Contracts.V4.ContractServiceFacilityCreate
    {
        ServiceFacilityId = "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
        ProviderIds = new HashSet<string>() { "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32" },
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**contractId:** `string` 
    
</dd>
</dl>

<dl>
<dd>

**request:** `ContractServiceFacilityCreate` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Contracts.V4.<a href="/src/Candid.Net/Contracts/V4/V4Client.cs">UpdateContractServiceFacilityAsync</a>(contractId, contractServiceFacilityId, ContractServiceFacilityUpdate { ... }) -> WithRawResponseTask&lt;ContractServiceFacility&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Deprecated. This endpoint is a temporary holdover from Contracts V3 and will be removed in a future release.
Use the dedicated service facility provider endpoints to manage providers
(GET/POST/DELETE /api/contracts/v4/{contract_id}/service-facilities/{contract_service_facility_id}/providers).
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Contracts.V4.UpdateContractServiceFacilityAsync(
    "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
    "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
    new global::Candid.Net.Contracts.V4.ContractServiceFacilityUpdate()
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**contractId:** `string` 
    
</dd>
</dl>

<dl>
<dd>

**contractServiceFacilityId:** `string` 
    
</dd>
</dl>

<dl>
<dd>

**request:** `ContractServiceFacilityUpdate` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Contracts.V4.<a href="/src/Candid.Net/Contracts/V4/V4Client.cs">GetContractServiceFacilityProvidersAsync</a>(contractId, contractServiceFacilityId, GetContractServiceFacilityProvidersRequest { ... }) -> WithRawResponseTask&lt;ContractProvidersPage&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Returns a paginated list of providers associated with a contract service facility.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Contracts.V4.GetContractServiceFacilityProvidersAsync(
    "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
    "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
    new GetContractServiceFacilityProvidersRequest()
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**contractId:** `string` 
    
</dd>
</dl>

<dl>
<dd>

**contractServiceFacilityId:** `string` 
    
</dd>
</dl>

<dl>
<dd>

**request:** `GetContractServiceFacilityProvidersRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Contracts.V4.<a href="/src/Candid.Net/Contracts/V4/V4Client.cs">AddContractServiceFacilityProvidersAsync</a>(contractId, contractServiceFacilityId, AddContractServiceFacilityProvidersRequest { ... }) -> WithRawResponseTask&lt;AddContractServiceFacilityProvidersResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Appends provider IDs to the contract service facility. Provider IDs already on the facility are silently ignored.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Contracts.V4.AddContractServiceFacilityProvidersAsync(
    "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
    "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
    new AddContractServiceFacilityProvidersRequest
    {
        ProviderIds = new HashSet<string>() { "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32" },
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**contractId:** `string` 
    
</dd>
</dl>

<dl>
<dd>

**contractServiceFacilityId:** `string` 
    
</dd>
</dl>

<dl>
<dd>

**request:** `AddContractServiceFacilityProvidersRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Contracts.V4.<a href="/src/Candid.Net/Contracts/V4/V4Client.cs">RemoveContractServiceFacilityProvidersAsync</a>(contractId, contractServiceFacilityId, RemoveContractServiceFacilityProvidersRequest { ... }) -> WithRawResponseTask&lt;ContractServiceFacilityProviderCount&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Removes the specified provider IDs from the contract service facility. Returns a 404 if any of the provided IDs are not currently associated.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Contracts.V4.RemoveContractServiceFacilityProvidersAsync(
    "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
    "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
    new RemoveContractServiceFacilityProvidersRequest
    {
        ProviderIds = new HashSet<string>() { "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32" },
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**contractId:** `string` 
    
</dd>
</dl>

<dl>
<dd>

**contractServiceFacilityId:** `string` 
    
</dd>
</dl>

<dl>
<dd>

**request:** `RemoveContractServiceFacilityProvidersRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Credentialing V2
<details><summary><code>client.Credentialing.V2.<a href="/src/Candid.Net/Credentialing/V2/V2Client.cs">CreateFacilityAsync</a>(FacilityCredentialingSpanCreate { ... }) -> WithRawResponseTask&lt;FacilityCredentialingSpan&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Credentialing.V2.CreateFacilityAsync(
    new global::Candid.Net.Credentialing.V2.FacilityCredentialingSpanCreate
    {
        ServiceFacilityId = "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
        ContractingProviderId = "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
        PayerUuid = "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `FacilityCredentialingSpanCreate` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Credentialing.V2.<a href="/src/Candid.Net/Credentialing/V2/V2Client.cs">GetFacilityAsync</a>(facilityCredentialingId) -> WithRawResponseTask&lt;FacilityCredentialingSpan&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Credentialing.V2.GetFacilityAsync("d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**facilityCredentialingId:** `string` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Credentialing.V2.<a href="/src/Candid.Net/Credentialing/V2/V2Client.cs">GetAllFacilitiesAsync</a>(GetAllFacilityCredentialingSpansRequest { ... }) -> WithRawResponseTask&lt;FacilityCredentialingSpanPage&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Credentialing.V2.GetAllFacilitiesAsync(
    new global::Candid.Net.Credentialing.V2.GetAllFacilityCredentialingSpansRequest()
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `GetAllFacilityCredentialingSpansRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Credentialing.V2.<a href="/src/Candid.Net/Credentialing/V2/V2Client.cs">DeleteFacilityAsync</a>(facilityCredentialingId) -> WithRawResponseTask</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Soft deletes a credentialing span rate from the system.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Credentialing.V2.DeleteFacilityAsync("d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**facilityCredentialingId:** `string` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Credentialing.V2.<a href="/src/Candid.Net/Credentialing/V2/V2Client.cs">UpdateFacilityAsync</a>(facilityCredentialingId, FacilityCredentialingSpanUpdate { ... }) -> WithRawResponseTask&lt;FacilityCredentialingSpan&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Credentialing.V2.UpdateFacilityAsync(
    "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
    new global::Candid.Net.Credentialing.V2.FacilityCredentialingSpanUpdate
    {
        ContractingProviderId = "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**facilityCredentialingId:** `string` 
    
</dd>
</dl>

<dl>
<dd>

**request:** `FacilityCredentialingSpanUpdate` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Credentialing.V2.<a href="/src/Candid.Net/Credentialing/V2/V2Client.cs">CreateAsync</a>(ProviderCredentialingSpanCreate { ... }) -> WithRawResponseTask&lt;ProviderCredentialingSpan&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Credentialing.V2.CreateAsync(
    new global::Candid.Net.Credentialing.V2.ProviderCredentialingSpanCreate
    {
        RenderingProviderId = "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
        ContractingProviderId = "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
        PayerUuid = "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
        Regions = new Regions(
            new Regions.States(
                new RegionStates
                {
                    States = new List<State>() { State.Aa, State.Aa },
                }
            )
        ),
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `ProviderCredentialingSpanCreate` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Credentialing.V2.<a href="/src/Candid.Net/Credentialing/V2/V2Client.cs">GetAsync</a>(providerCredentialingId) -> WithRawResponseTask&lt;ProviderCredentialingSpan&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Credentialing.V2.GetAsync("d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**providerCredentialingId:** `string` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Credentialing.V2.<a href="/src/Candid.Net/Credentialing/V2/V2Client.cs">GetAllAsync</a>(GetAllProviderCredentialingSpansRequest { ... }) -> WithRawResponseTask&lt;ProviderCredentialingSpanPage&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Credentialing.V2.GetAllAsync(
    new global::Candid.Net.Credentialing.V2.GetAllProviderCredentialingSpansRequest()
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `GetAllProviderCredentialingSpansRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Credentialing.V2.<a href="/src/Candid.Net/Credentialing/V2/V2Client.cs">DeleteAsync</a>(providerCredentialingId) -> WithRawResponseTask</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Soft deletes a credentialing span rate from the system.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Credentialing.V2.DeleteAsync("d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**providerCredentialingId:** `string` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Credentialing.V2.<a href="/src/Candid.Net/Credentialing/V2/V2Client.cs">UpdateAsync</a>(providerCredentialingId, ProviderCredentialingSpanUpdate { ... }) -> WithRawResponseTask&lt;ProviderCredentialingSpan&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Partially updates a credentialing span. Only fields included in the request are changed; omitted fields keep their current values.
**Warning:** explicitly sending `null` for `start_date` clears that field in the database. Omit `start_date` entirely to leave it unchanged, and send a complete (PUT-style) representation in a single PATCH request rather than partial or empty field values.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Credentialing.V2.UpdateAsync(
    "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
    new global::Candid.Net.Credentialing.V2.ProviderCredentialingSpanUpdate()
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**providerCredentialingId:** `string` 
    
</dd>
</dl>

<dl>
<dd>

**request:** `ProviderCredentialingSpanUpdate` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Credentialing V3
<details><summary><code>client.Credentialing.V3.<a href="/src/Candid.Net/Credentialing/V3/V3Client.cs">CreateFacilityAsync</a>(FacilityCredentialingSpanCreate { ... }) -> WithRawResponseTask&lt;FacilityCredentialingSpan&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Credentialing.V3.CreateFacilityAsync(
    new global::Candid.Net.Credentialing.V3.FacilityCredentialingSpanCreate
    {
        ServiceFacilityId = "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
        ContractingProviderId = "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
        CredentialingPayer = new CredentialingCreatePayer(
            new global::Candid.Net.Credentialing.V3.CredentialingCreatePayer.PayerUuid(
                "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32"
            )
        ),
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `FacilityCredentialingSpanCreate` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Credentialing.V3.<a href="/src/Candid.Net/Credentialing/V3/V3Client.cs">GetFacilityAsync</a>(facilityCredentialingId) -> WithRawResponseTask&lt;FacilityCredentialingSpan&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Credentialing.V3.GetFacilityAsync("d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**facilityCredentialingId:** `string` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Credentialing.V3.<a href="/src/Candid.Net/Credentialing/V3/V3Client.cs">GetAllFacilitiesAsync</a>(GetAllFacilityCredentialingSpansRequest { ... }) -> WithRawResponseTask&lt;FacilityCredentialingSpanPage&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Credentialing.V3.GetAllFacilitiesAsync(
    new global::Candid.Net.Credentialing.V3.GetAllFacilityCredentialingSpansRequest()
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `GetAllFacilityCredentialingSpansRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Credentialing.V3.<a href="/src/Candid.Net/Credentialing/V3/V3Client.cs">DeleteFacilityAsync</a>(facilityCredentialingId) -> WithRawResponseTask</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Soft deletes a credentialing span rate from the system.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Credentialing.V3.DeleteFacilityAsync("d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**facilityCredentialingId:** `string` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Credentialing.V3.<a href="/src/Candid.Net/Credentialing/V3/V3Client.cs">UpdateFacilityAsync</a>(facilityCredentialingId, FacilityCredentialingSpanUpdate { ... }) -> WithRawResponseTask&lt;FacilityCredentialingSpan&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Credentialing.V3.UpdateFacilityAsync(
    "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
    new global::Candid.Net.Credentialing.V3.FacilityCredentialingSpanUpdate()
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**facilityCredentialingId:** `string` 
    
</dd>
</dl>

<dl>
<dd>

**request:** `FacilityCredentialingSpanUpdate` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Credentialing.V3.<a href="/src/Candid.Net/Credentialing/V3/V3Client.cs">CreateAsync</a>(ProviderCredentialingSpanCreate { ... }) -> WithRawResponseTask&lt;ProviderCredentialingSpan&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Credentialing.V3.CreateAsync(
    new global::Candid.Net.Credentialing.V3.ProviderCredentialingSpanCreate
    {
        RenderingProviderId = "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
        ContractingProviderId = "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
        CredentialingPayer = new CredentialingCreatePayer(
            new global::Candid.Net.Credentialing.V3.CredentialingCreatePayer.PayerUuid(
                "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32"
            )
        ),
        Regions = new Regions(
            new Regions.States(
                new RegionStates
                {
                    States = new List<State>() { State.Aa, State.Aa },
                }
            )
        ),
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `ProviderCredentialingSpanCreate` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Credentialing.V3.<a href="/src/Candid.Net/Credentialing/V3/V3Client.cs">GetAsync</a>(providerCredentialingId) -> WithRawResponseTask&lt;ProviderCredentialingSpan&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Credentialing.V3.GetAsync("d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**providerCredentialingId:** `string` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Credentialing.V3.<a href="/src/Candid.Net/Credentialing/V3/V3Client.cs">GetAllAsync</a>(GetAllProviderCredentialingSpansRequest { ... }) -> WithRawResponseTask&lt;ProviderCredentialingSpanPage&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Credentialing.V3.GetAllAsync(
    new global::Candid.Net.Credentialing.V3.GetAllProviderCredentialingSpansRequest()
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `GetAllProviderCredentialingSpansRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Credentialing.V3.<a href="/src/Candid.Net/Credentialing/V3/V3Client.cs">DeleteAsync</a>(providerCredentialingId) -> WithRawResponseTask</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Soft deletes a credentialing span rate from the system.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Credentialing.V3.DeleteAsync("d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**providerCredentialingId:** `string` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Credentialing.V3.<a href="/src/Candid.Net/Credentialing/V3/V3Client.cs">UpdateAsync</a>(providerCredentialingId, ProviderCredentialingSpanUpdate { ... }) -> WithRawResponseTask&lt;ProviderCredentialingSpan&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Partially updates a credentialing span. Only fields included in the request are changed; omitted fields keep their current values.
**Warning:** explicitly sending `null` for `start_date` clears that field in the database. Omit `start_date` entirely to leave it unchanged, and send a complete (PUT-style) representation in a single PATCH request rather than partial or empty field values.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Credentialing.V3.UpdateAsync(
    "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
    new global::Candid.Net.Credentialing.V3.ProviderCredentialingSpanUpdate()
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**providerCredentialingId:** `string` 
    
</dd>
</dl>

<dl>
<dd>

**request:** `ProviderCredentialingSpanUpdate` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## CustomSchemas V1
<details><summary><code>client.CustomSchemas.V1.<a href="/src/Candid.Net/CustomSchemas/V1/V1Client.cs">GetMultiAsync</a>(GetMultiCustomSchemasRequest { ... }) -> WithRawResponseTask&lt;SchemaGetMultiResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Returns all custom schemas.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.CustomSchemas.V1.GetMultiAsync(new GetMultiCustomSchemasRequest());
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `GetMultiCustomSchemasRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.CustomSchemas.V1.<a href="/src/Candid.Net/CustomSchemas/V1/V1Client.cs">GetAsync</a>(schemaId) -> WithRawResponseTask&lt;Schema&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Return a custom schema with a given ID.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.CustomSchemas.V1.GetAsync("ec096b13-f80a-471d-aaeb-54b021c9d582");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**schemaId:** `string` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.CustomSchemas.V1.<a href="/src/Candid.Net/CustomSchemas/V1/V1Client.cs">CreateAsync</a>(SchemaCreate { ... }) -> WithRawResponseTask&lt;Schema&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Create custom schema with a set of typed keys. Schema keys can be referenced as inputs in user-configurable rules in the Rules
Engine, and key-value pairs can be attached to claims via the Encounters API.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.CustomSchemas.V1.CreateAsync(
    new SchemaCreate
    {
        Name = "General Medicine",
        Description = "Values associated with a generic visit",
        Fields = new List<SchemaField>()
        {
            new SchemaField { Key = "provider_category", Type = Primitive.String },
            new SchemaField { Key = "is_urgent_care", Type = Primitive.Boolean },
            new SchemaField { Key = "bmi", Type = Primitive.Double },
            new SchemaField { Key = "age", Type = Primitive.Integer },
        },
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `SchemaCreate` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.CustomSchemas.V1.<a href="/src/Candid.Net/CustomSchemas/V1/V1Client.cs">UpdateAsync</a>(schemaId, SchemaUpdate { ... }) -> WithRawResponseTask&lt;Schema&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Update the name, description, or keys on a preexisting schema.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.CustomSchemas.V1.UpdateAsync(
    "ec096b13-f80a-471d-aaeb-54b021c9d582",
    new SchemaUpdate
    {
        Name = "General Medicine and Health",
        Description = "Values collected during all visits",
        FieldsToAdd = new List<SchemaField>()
        {
            new SchemaField { Key = "visit_type", Type = Primitive.String },
        },
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**schemaId:** `string` 
    
</dd>
</dl>

<dl>
<dd>

**request:** `SchemaUpdate` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Dashboarding V1
<details><summary><code>client.Dashboarding.V1.<a href="/src/Candid.Net/Dashboarding/V1/V1Client.cs">QueryMetricsAsync</a>(IEnumerable&lt;MetricQuery&gt; { ... }) -> WithRawResponseTask&lt;MetricsQueryResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieves values for one or more metrics. Each metric is computed independently, so a
metric that cannot be resolved returns an `error` on its own result rather than failing
the request.

Each query reads current state by default. Count metrics also accept a `yesterday`
snapshot, so day-over-day change is computed by querying both and taking the difference.

See the [Metrics Reference](/docs/dashboarding-metrics) for the full catalog, including
value types and staleness SLAs.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Dashboarding.V1.QueryMetricsAsync(
    new List<MetricQuery>()
    {
        new MetricQuery { Metric = MetricName.PatientTotalBalanceV1 },
        new MetricQuery { Metric = MetricName.PatientTotalBalanceV1 },
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `IEnumerable<MetricQuery>` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Eligibility V2
<details><summary><code>client.Eligibility.V2.<a href="/src/Candid.Net/Eligibility/V2/V2Client.cs">CreateAvailityEligibilityCheckAsync</a>(EligibilityRequest { ... }) -> WithRawResponseTask&lt;string&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Eligibility.V2.CreateAvailityEligibilityCheckAsync(
    new global::Candid.Net.Eligibility.V2.EligibilityRequest
    {
        MemberId = "member_id",
        PayerId = "payer_id",
        PayerName = "payer_name",
        ProviderNpi = "provider_npi",
        DateOfService = new DateTime(2024, 01, 15, 09, 30, 00, 000),
        ServiceTypeCodes = new List<string>() { "service_type_codes", "service_type_codes" },
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `EligibilityRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Eligibility.V2.<a href="/src/Candid.Net/Eligibility/V2/V2Client.cs">SubmitEligibilityCheckAvailityAsync</a>() -> WithRawResponseTask&lt;object&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

<Tip>Candid is deprecating support for this endpoint. It is instead recommended to use [Candid's Stedi passthrough endpoint](https://docs.joincandidhealth.com/api-reference/pre-encounter/eligibility-checks/v-1/post).
For assistance with the transition, please reference the [Transitioning to Candid's New Eligibility Endpoint](https://support.joincandidhealth.com/hc/en-us/articles/34918552872980) document in the Candid Support Center.</Tip>

**Availity has transitioned their GET endpoint to a POST endpoint. Candid has updated their pass-through integration to enable backwards compatibility for the GET endpoint so that customers do not have to immediately update their integrations.**

**Candid recommends integrations with the [POST endpoint](https://docs.joincandidhealth.com/api-reference/eligibility/v-2/submit-eligibility-check-availity-post) to ensure the best possible integration experience. Given the transition, Availity’s documentation will be out of sync with this endpoint.**

If you'd like access to this endpoint, please reach out to support@joincandidhealth.com with the subject line "Action: Activate Availity Eligibility API Endpoint

This API is a wrapper around Availity's coverages API. Below are some helpful documentation links:

- [Availity - Coverages 1.0.0 API](https://developer.availity.com/partner/documentation#c_coverages_references)
- [Candid Availity Eligibility Integration Guide](https://support.joincandidhealth.com/hc/en-us/articles/24218441631892--Availity-Eligibility-Integration-Guide)

A schema of the response object can be found here: [Availity Docs](https://developer.availity.com/partner/product/191210/api/190898#/Coverages_100/operation/%2Fcoverages%2F{id}/get)
* Note Availity requires a free developer account to access this documentation.

Check connection status of Availity API and partners here:
- [Availity Trading Partner Connection Status](https://www.availity.com/status/)
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Eligibility.V2.SubmitEligibilityCheckAvailityAsync();
```
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Eligibility.V2.<a href="/src/Candid.Net/Eligibility/V2/V2Client.cs">SubmitEligibilityCheckAvailityPostAsync</a>(object { ... }) -> WithRawResponseTask&lt;object&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

<Tip>Candid is deprecating support for this endpoint. It is instead recommended to use [Candid's Stedi passthrough endpoint](https://docs.joincandidhealth.com/api-reference/pre-encounter/eligibility-checks/v-1/post).
For assistance with the transition, please reference the [Transitioning to Candid's New Eligibility Endpoint](https://support.joincandidhealth.com/hc/en-us/articles/34918552872980) document in the Candid Support Center.</Tip>

If you'd like access to this endpoint, please reach out to support@joincandidhealth.com with the subject line "Action: Activate Availity Eligibility API Endpoint

This API is a wrapper around Availity's coverages API. Below are some helpful documentation links:

- [Availity - Coverages 1.0.0 API](https://developer.availity.com/partner/documentation#c_coverages_references)
- [Candid Availity Eligibility Integration Guide](https://support.joincandidhealth.com/hc/en-us/articles/24218441631892--Availity-Eligibility-Integration-Guide)

A schema of the response object can be found here: [Availity Docs](https://developer.availity.com/partner/product/191210/api/190898#/Coverages_100/operation/%2Fcoverages%2F{id}/get)
* Note Availity requires a free developer account to access this documentation.

Check connection status of Availity API and partners here:
- [Availity Trading Partner Connection Status](https://www.availity.com/status/)
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Eligibility.V2.SubmitEligibilityCheckAvailityPostAsync(
    new Dictionary<object, object?>() { { "key", "value" } }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `object` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Eligibility.V2.<a href="/src/Candid.Net/Eligibility/V2/V2Client.cs">FindAvailityEligibilityResultsAsync</a>(FindAvailityEligibilityResultsRequest { ... }) -> WithRawResponseTask&lt;FindAvailityEligibilityResultsResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Eligibility.V2.FindAvailityEligibilityResultsAsync(
    new FindAvailityEligibilityResultsRequest
    {
        MemberId = "member_id",
        PayerId = "payer_id",
        DateOfService = new DateTime(2024, 01, 15, 09, 30, 00, 000),
        ProviderNpi = "provider_npi",
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `FindAvailityEligibilityResultsRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Eligibility.V2.<a href="/src/Candid.Net/Eligibility/V2/V2Client.cs">GetByIdAsync</a>(eligibilityCheckId) -> WithRawResponseTask&lt;AvailityEligibilityResult&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Eligibility.V2.GetByIdAsync("d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**eligibilityCheckId:** `string` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## EncounterAttachments V1
<details><summary><code>client.EncounterAttachments.V1.<a href="/src/Candid.Net/EncounterAttachments/V1/V1Client.cs">GetAsync</a>(encounterId) -> WithRawResponseTask&lt;IEnumerable&lt;EncounterAttachment&gt;&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.EncounterAttachments.V1.GetAsync("d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**encounterId:** `string` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.EncounterAttachments.V1.<a href="/src/Candid.Net/EncounterAttachments/V1/V1Client.cs">GetByChargeCaptureExternalIdAsync</a>(chargeCaptureExternalId) -> WithRawResponseTask&lt;IEnumerable&lt;ChargeCaptureAttachment&gt;&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Returns all attachments associated with the given charge capture external ID.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.EncounterAttachments.V1.GetByChargeCaptureExternalIdAsync(
    "charge_capture_external_id"
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**chargeCaptureExternalId:** `string` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.EncounterAttachments.V1.<a href="/src/Candid.Net/EncounterAttachments/V1/V1Client.cs">DeleteByChargeCaptureExternalIdAsync</a>(chargeCaptureExternalId, DeleteExternalAttachmentRequest { ... }) -> WithRawResponseTask</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Deletes an attachment associated with the given charge capture external ID.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.EncounterAttachments.V1.DeleteByChargeCaptureExternalIdAsync(
    "charge_capture_external_id",
    new DeleteExternalAttachmentRequest { AttachmentId = "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32" }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**chargeCaptureExternalId:** `string` 
    
</dd>
</dl>

<dl>
<dd>

**request:** `DeleteExternalAttachmentRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.EncounterAttachments.V1.<a href="/src/Candid.Net/EncounterAttachments/V1/V1Client.cs">DeleteAsync</a>(encounterId, DeleteAttachmentRequest { ... }) -> WithRawResponseTask</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.EncounterAttachments.V1.DeleteAsync(
    "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
    new DeleteAttachmentRequest { AttachmentId = "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32" }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**encounterId:** `string` 
    
</dd>
</dl>

<dl>
<dd>

**request:** `DeleteAttachmentRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## EncounterProviders V2
<details><summary><code>client.EncounterProviders.V2.<a href="/src/Candid.Net/EncounterProviders/V2/V2Client.cs">UpdateReferringProviderAsync</a>(encounterId, ReferringProviderUpdate { ... }) -> WithRawResponseTask&lt;EncounterProvider&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.EncounterProviders.V2.UpdateReferringProviderAsync(
    "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
    new ReferringProviderUpdate()
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**encounterId:** `string` 
    
</dd>
</dl>

<dl>
<dd>

**request:** `ReferringProviderUpdate` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.EncounterProviders.V2.<a href="/src/Candid.Net/EncounterProviders/V2/V2Client.cs">UpdateInitialReferringProviderAsync</a>(encounterId, InitialReferringProviderUpdate { ... }) -> WithRawResponseTask&lt;EncounterProvider&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.EncounterProviders.V2.UpdateInitialReferringProviderAsync(
    "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
    new InitialReferringProviderUpdate()
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**encounterId:** `string` 
    
</dd>
</dl>

<dl>
<dd>

**request:** `InitialReferringProviderUpdate` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.EncounterProviders.V2.<a href="/src/Candid.Net/EncounterProviders/V2/V2Client.cs">UpdateSupervisingProviderAsync</a>(encounterId, SupervisingProviderUpdate { ... }) -> WithRawResponseTask&lt;EncounterProvider&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.EncounterProviders.V2.UpdateSupervisingProviderAsync(
    "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
    new SupervisingProviderUpdate()
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**encounterId:** `string` 
    
</dd>
</dl>

<dl>
<dd>

**request:** `SupervisingProviderUpdate` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.EncounterProviders.V2.<a href="/src/Candid.Net/EncounterProviders/V2/V2Client.cs">UpdateOrderingProviderAsync</a>(serviceLineId, OrderingProviderUpdate { ... }) -> WithRawResponseTask&lt;EncounterProvider&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.EncounterProviders.V2.UpdateOrderingProviderAsync(
    "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
    new OrderingProviderUpdate()
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**serviceLineId:** `string` 
    
</dd>
</dl>

<dl>
<dd>

**request:** `OrderingProviderUpdate` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.EncounterProviders.V2.<a href="/src/Candid.Net/EncounterProviders/V2/V2Client.cs">CreateReferringProviderAsync</a>(encounterId, ReferringProvider { ... }) -> WithRawResponseTask&lt;EncounterProvider&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.EncounterProviders.V2.CreateReferringProviderAsync(
    "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
    new ReferringProvider { Npi = "npi" }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**encounterId:** `string` 
    
</dd>
</dl>

<dl>
<dd>

**request:** `ReferringProvider` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.EncounterProviders.V2.<a href="/src/Candid.Net/EncounterProviders/V2/V2Client.cs">CreateInitialReferringProviderAsync</a>(encounterId, InitialReferringProvider { ... }) -> WithRawResponseTask&lt;EncounterProvider&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.EncounterProviders.V2.CreateInitialReferringProviderAsync(
    "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
    new InitialReferringProvider { Npi = "npi" }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**encounterId:** `string` 
    
</dd>
</dl>

<dl>
<dd>

**request:** `InitialReferringProvider` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.EncounterProviders.V2.<a href="/src/Candid.Net/EncounterProviders/V2/V2Client.cs">CreateSupervisingProviderAsync</a>(encounterId, SupervisingProvider { ... }) -> WithRawResponseTask&lt;EncounterProvider&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.EncounterProviders.V2.CreateSupervisingProviderAsync(
    "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
    new SupervisingProvider { Npi = "npi" }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**encounterId:** `string` 
    
</dd>
</dl>

<dl>
<dd>

**request:** `SupervisingProvider` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.EncounterProviders.V2.<a href="/src/Candid.Net/EncounterProviders/V2/V2Client.cs">CreateOrderingProviderAsync</a>(serviceLineId, OrderingProvider { ... }) -> WithRawResponseTask&lt;EncounterProvider&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.EncounterProviders.V2.CreateOrderingProviderAsync(
    "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
    new OrderingProvider { Npi = "npi" }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**serviceLineId:** `string` 
    
</dd>
</dl>

<dl>
<dd>

**request:** `OrderingProvider` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.EncounterProviders.V2.<a href="/src/Candid.Net/EncounterProviders/V2/V2Client.cs">DeleteReferringProviderAsync</a>(encounterId) -> WithRawResponseTask</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.EncounterProviders.V2.DeleteReferringProviderAsync(
    "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32"
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**encounterId:** `string` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.EncounterProviders.V2.<a href="/src/Candid.Net/EncounterProviders/V2/V2Client.cs">DeleteInitialReferringProviderAsync</a>(encounterId) -> WithRawResponseTask</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.EncounterProviders.V2.DeleteInitialReferringProviderAsync(
    "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32"
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**encounterId:** `string` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.EncounterProviders.V2.<a href="/src/Candid.Net/EncounterProviders/V2/V2Client.cs">DeleteSupervisingProviderAsync</a>(encounterId) -> WithRawResponseTask</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.EncounterProviders.V2.DeleteSupervisingProviderAsync(
    "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32"
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**encounterId:** `string` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.EncounterProviders.V2.<a href="/src/Candid.Net/EncounterProviders/V2/V2Client.cs">DeleteOrderingProviderAsync</a>(serviceLineId) -> WithRawResponseTask</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.EncounterProviders.V2.DeleteOrderingProviderAsync(
    "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32"
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**serviceLineId:** `string` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## EncounterSupplementalInformation V1
<details><summary><code>client.EncounterSupplementalInformation.V1.<a href="/src/Candid.Net/EncounterSupplementalInformation/V1/V1Client.cs">GetAsync</a>(encounterId) -> WithRawResponseTask&lt;IEnumerable&lt;SupplementalInformation&gt;&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.EncounterSupplementalInformation.V1.GetAsync("d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**encounterId:** `string` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.EncounterSupplementalInformation.V1.<a href="/src/Candid.Net/EncounterSupplementalInformation/V1/V1Client.cs">CreateAsync</a>(encounterId, CreateSupplementalInformationRequest { ... }) -> WithRawResponseTask&lt;SupplementalInformation&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.EncounterSupplementalInformation.V1.CreateAsync(
    "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
    new CreateSupplementalInformationRequest
    {
        AttachmentReportTypeCode = ReportTypeCode.C03,
        AttachmentTransmissionCode = ReportTransmissionCode.Caa,
        AttachmentInclusion = AttachmentInclusion.NotIncluded,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**encounterId:** `string` 
    
</dd>
</dl>

<dl>
<dd>

**request:** `CreateSupplementalInformationRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.EncounterSupplementalInformation.V1.<a href="/src/Candid.Net/EncounterSupplementalInformation/V1/V1Client.cs">UpdateAsync</a>(encounterId, supplementalInformationId, UpdateSupplementalInformationRequest { ... }) -> WithRawResponseTask&lt;SupplementalInformation&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.EncounterSupplementalInformation.V1.UpdateAsync(
    "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
    "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
    new UpdateSupplementalInformationRequest()
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**encounterId:** `string` 
    
</dd>
</dl>

<dl>
<dd>

**supplementalInformationId:** `string` 
    
</dd>
</dl>

<dl>
<dd>

**request:** `UpdateSupplementalInformationRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.EncounterSupplementalInformation.V1.<a href="/src/Candid.Net/EncounterSupplementalInformation/V1/V1Client.cs">DeleteAsync</a>(encounterId, supplementalInformationId) -> WithRawResponseTask</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.EncounterSupplementalInformation.V1.DeleteAsync(
    "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
    "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32"
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**encounterId:** `string` 
    
</dd>
</dl>

<dl>
<dd>

**supplementalInformationId:** `string` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Encounters V4
<details><summary><code>client.Encounters.V4.<a href="/src/Candid.Net/Encounters/V4/V4Client.cs">GetAllAsync</a>(GetAllEncountersRequest { ... }) -> WithRawResponseTask&lt;EncounterPage&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Encounters.V4.GetAllAsync(
    new GetAllEncountersRequest
    {
        Limit = 100,
        ClaimStatus = ClaimStatus.BillerReceived,
        Sort = EncounterSortOptions.CreatedAtAsc,
        PageToken = "eyJ0b2tlbiI6IjEiLCJwYWdlX3Rva2VuIjoiMiJ9",
        DateOfServiceMin = new DateOnly(2019, 8, 24),
        DateOfServiceMax = new DateOnly(2019, 8, 25),
        PrimaryPayerNames = "Medicare,Medicaid",
        SearchTerm = "doe",
        ExternalId = "123456",
        DiagnosesUpdatedSince = new DateTime(2019, 08, 24, 14, 15, 22, 000),
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `GetAllEncountersRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Encounters.V4.<a href="/src/Candid.Net/Encounters/V4/V4Client.cs">GetAsync</a>(encounterId) -> WithRawResponseTask&lt;Encounter&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Encounters.V4.GetAsync("d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**encounterId:** `string` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Encounters.V4.<a href="/src/Candid.Net/Encounters/V4/V4Client.cs">CreateUniversalAsync</a>(UniversalEncounterCreate { ... }) -> WithRawResponseTask&lt;Encounter&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Notice: The UB-04 Data File, 2025, is copyrighted by American Hospital Association (AHA), Chicago, Illinois.
No portion of the THE UB-04 Data File, may be reproduced, stored in a retrieval system, or transmitted,
in any form or by any means, electronic, mechanical, photocopying, recording, or otherwise, without prior
express, written consent of AHA.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Encounters.V4.CreateUniversalAsync(
    new UniversalEncounterCreate
    {
        BillingProvider = new BillingProvider
        {
            Address = new StreetAddressLongZip
            {
                ZipPlusFourCode = "zip_plus_four_code",
                Address1 = "address1",
                City = "city",
                State = State.Aa,
                ZipCode = "zip_code",
            },
            TaxId = "tax_id",
            Npi = "npi",
        },
        SubmissionExpectation = EncounterSubmissionExpectation.TargetProfessional,
        Patient = new PatientCreate
        {
            ExternalId = "external_id",
            DateOfBirth = new DateOnly(2023, 1, 15),
            Address = new StreetAddressShortZip
            {
                Address1 = "address1",
                City = "city",
                State = State.Aa,
                ZipCode = "zip_code",
            },
            FirstName = "first_name",
            LastName = "last_name",
            Gender = global::Candid.Net.Individual.Gender.Male,
        },
        ResponsibleParty = ResponsiblePartyType.InsurancePay,
        ExternalId = "external_id",
        PatientAuthorizedRelease = true,
        BenefitsAssignedToProvider = true,
        ProviderAcceptsAssignment = true,
        BillableStatus = BillableStatusType.Billable,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `UniversalEncounterCreate` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Encounters.V4.<a href="/src/Candid.Net/Encounters/V4/V4Client.cs">CreateAsync</a>(EncounterCreate { ... }) -> WithRawResponseTask&lt;Encounter&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Encounters.V4.CreateAsync(
    new EncounterCreate
    {
        BillingProvider = new BillingProvider
        {
            Address = new StreetAddressLongZip
            {
                ZipPlusFourCode = "zip_plus_four_code",
                Address1 = "address1",
                City = "city",
                State = State.Aa,
                ZipCode = "zip_code",
            },
            TaxId = "tax_id",
            Npi = "npi",
        },
        Diagnoses = new List<DiagnosisCreate>()
        {
            new DiagnosisCreate { CodeType = DiagnosisTypeCode.Abf, Code = "code" },
            new DiagnosisCreate { CodeType = DiagnosisTypeCode.Abf, Code = "code" },
        },
        PlaceOfServiceCode = FacilityTypeCode.Pharmacy,
        RenderingProvider = new RenderingProvider { Npi = "npi" },
        Patient = new PatientCreate
        {
            ExternalId = "external_id",
            DateOfBirth = new DateOnly(2023, 1, 15),
            Address = new StreetAddressShortZip
            {
                Address1 = "address1",
                City = "city",
                State = State.Aa,
                ZipCode = "zip_code",
            },
            FirstName = "first_name",
            LastName = "last_name",
            Gender = global::Candid.Net.Individual.Gender.Male,
        },
        ResponsibleParty = ResponsiblePartyType.InsurancePay,
        ExternalId = "external_id",
        PatientAuthorizedRelease = true,
        BenefitsAssignedToProvider = true,
        ProviderAcceptsAssignment = true,
        BillableStatus = BillableStatusType.Billable,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `EncounterCreate` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Encounters.V4.<a href="/src/Candid.Net/Encounters/V4/V4Client.cs">CreateFromPreEncounterPatientUniversalAsync</a>(UniversalEncounterCreateFromPreEncounter { ... }) -> WithRawResponseTask&lt;Encounter&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Create an encounter from a pre-encounter patient and appointment. This endpoint is intended to be used by consumers who are managing
patients and appointments in the pre-encounter service and is currently under development. Consumers who are not taking advantage
of the pre-encounter service should use the standard create endpoint.

The endpoint will create an encounter from the provided fields, pulling information from the provided patient and appointment objects
where applicable. In particular, the following fields are populated from the patient and appointment objects:
  - Patient
  - Referring Provider
  - Subscriber Primary
  - Subscriber Secondary
  - Referral Number
  - Responsible Party
  - Guarantor

Utilizing this endpoint opts you into automatic updating of the encounter when the patient or appointment is updated, assuming the
encounter has not already been submitted or adjudicated.

Notice: The UB-04 Data File, 2025, is copyrighted by American Hospital Association (AHA), Chicago, Illinois.
No portion of the THE UB-04 Data File, may be reproduced, stored in a retrieval system, or transmitted,
in any form or by any means, electronic, mechanical, photocopying, recording, or otherwise, without prior
express, written consent of AHA.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Encounters.V4.CreateFromPreEncounterPatientUniversalAsync(
    new UniversalEncounterCreateFromPreEncounter
    {
        SubmissionExpectation = EncounterSubmissionExpectation.TargetProfessional,
        PreEncounterPatientId = "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
        PreEncounterAppointmentIds = new List<string>()
        {
            "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
            "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
        },
        BillingProvider = new BillingProvider
        {
            Address = new StreetAddressLongZip
            {
                ZipPlusFourCode = "zip_plus_four_code",
                Address1 = "address1",
                City = "city",
                State = State.Aa,
                ZipCode = "zip_code",
            },
            TaxId = "tax_id",
            Npi = "npi",
        },
        ExternalId = "external_id",
        PatientAuthorizedRelease = true,
        BenefitsAssignedToProvider = true,
        ProviderAcceptsAssignment = true,
        BillableStatus = BillableStatusType.Billable,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `UniversalEncounterCreateFromPreEncounter` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Encounters.V4.<a href="/src/Candid.Net/Encounters/V4/V4Client.cs">CreateFromPreEncounterPatientAsync</a>(EncounterCreateFromPreEncounter { ... }) -> WithRawResponseTask&lt;Encounter&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Create an encounter from a pre-encounter patient and appointment. This endpoint is intended to be used by consumers who are managing
patients and appointments in the pre-encounter service and is currently under development. Consumers who are not taking advantage
of the pre-encounter service should use the standard create endpoint.

The endpoint will create an encounter from the provided fields, pulling information from the provided patient and appointment objects
where applicable. In particular, the following fields are populated from the patient and appointment objects:
  - Patient
  - Referring Provider
  - Subscriber Primary
  - Subscriber Secondary
  - Referral Number
  - Responsible Party
  - Guarantor

Utilizing this endpoint opts you into automatic updating of the encounter when the patient or appointment is updated, assuming the
encounter has not already been submitted or adjudicated.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Encounters.V4.CreateFromPreEncounterPatientAsync(
    new EncounterCreateFromPreEncounter
    {
        RenderingProvider = new RenderingProvider { Npi = "npi" },
        PlaceOfServiceCode = FacilityTypeCode.Pharmacy,
        Diagnoses = new List<DiagnosisCreate>()
        {
            new DiagnosisCreate { CodeType = DiagnosisTypeCode.Abf, Code = "code" },
            new DiagnosisCreate { CodeType = DiagnosisTypeCode.Abf, Code = "code" },
        },
        PreEncounterPatientId = "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
        PreEncounterAppointmentIds = new List<string>()
        {
            "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
            "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
        },
        BillingProvider = new BillingProvider
        {
            Address = new StreetAddressLongZip
            {
                ZipPlusFourCode = "zip_plus_four_code",
                Address1 = "address1",
                City = "city",
                State = State.Aa,
                ZipCode = "zip_code",
            },
            TaxId = "tax_id",
            Npi = "npi",
        },
        ExternalId = "external_id",
        PatientAuthorizedRelease = true,
        BenefitsAssignedToProvider = true,
        ProviderAcceptsAssignment = true,
        BillableStatus = BillableStatusType.Billable,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `EncounterCreateFromPreEncounter` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Encounters.V4.<a href="/src/Candid.Net/Encounters/V4/V4Client.cs">UpdateUniversalAsync</a>(encounterId, UniversalEncounterUpdate { ... }) -> WithRawResponseTask&lt;Encounter&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Notice: The UB-04 Data File, 2025, is copyrighted by American Hospital Association (AHA), Chicago, Illinois.
No portion of the THE UB-04 Data File, may be reproduced, stored in a retrieval system, or transmitted,
in any form or by any means, electronic, mechanical, photocopying, recording, or otherwise, without prior
express, written consent of AHA.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Encounters.V4.UpdateUniversalAsync(
    "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
    new UniversalEncounterUpdate()
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**encounterId:** `string` 
    
</dd>
</dl>

<dl>
<dd>

**request:** `UniversalEncounterUpdate` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Encounters.V4.<a href="/src/Candid.Net/Encounters/V4/V4Client.cs">UpdateAsync</a>(encounterId, EncounterUpdate { ... }) -> WithRawResponseTask&lt;Encounter&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Encounters.V4.UpdateAsync(
    "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
    new EncounterUpdate()
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**encounterId:** `string` 
    
</dd>
</dl>

<dl>
<dd>

**request:** `EncounterUpdate` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## EnterpriseConfig V1
<details><summary><code>client.EnterpriseConfig.V1.<a href="/src/Candid.Net/EnterpriseConfig/V1/V1Client.cs">GetAsync</a>() -> WithRawResponseTask&lt;EnterprisePermissions&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.EnterpriseConfig.V1.GetAsync();
```
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Events V1
<details><summary><code>client.Events.V1.<a href="/src/Candid.Net/Events/V1/V1Client.cs">ScanAsync</a>(GetEventScanRequest { ... }) -> WithRawResponseTask&lt;EventScanPage&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Scans the last 30 days of events. All results are sorted by created date, descending.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Events.V1.ScanAsync(new GetEventScanRequest());
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `GetEventScanRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Events.V1.<a href="/src/Candid.Net/Events/V1/V1Client.cs">GetAsync</a>(eventId) -> WithRawResponseTask&lt;Event&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Events.V1.GetAsync("d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**eventId:** `string` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Exports V3
<details><summary><code>client.Exports.V3.<a href="/src/Candid.Net/Exports/V3/V3Client.cs">GetExportsAsync</a>(GetExportsRequest { ... }) -> WithRawResponseTask&lt;GetExportsResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

<Warning>
API-based exports are in the process of being deprecated in favor of Candid Data Share and are not being offered to new customers.
Please see the [Candid Data Share docs](https://docs.joincandidhealth.com/introduction/candid-data-share) for more information.
</Warning>

Retrieve CSV-formatted reports on claim submissions and outcomes. This endpoint returns Export objects that contain an
authenticated URL to a customer's reports with a 2min TTL. The schema for the CSV export can be found [here](https://app.joincandidhealth.com/files/exports_schema.csv).

**Schema changes:** Changing column order, removing columns, or changing the name of a column is considered a
[Breaking Change](../../../api-principles/breaking-changes). Adding new columns to the end of the Exports file is not considered a
Breaking Change and happens periodically. For this reason, it is important that any downstream automation or processes built on top
of Candid Health's export files be resilient to the addition of new columns at the end of the file.

**SLA guarantees:** Files for a given date are guaranteed to be available after 3 business days. For example, Friday's file will be
available by Wednesday at the latest. If file generation is still in progress upon request before 3 business days have passed, the
caller will receive a 422 response. If the file has already been generated, it will be served. Historic files should be available
up to 90 days in the past by default. Please email our [Support team](mailto:support@joincandidhealth.com) with any data requests
outside of these stated guarantees.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Exports.V3.GetExportsAsync(
    new GetExportsRequest
    {
        StartDate = new DateOnly(2023, 10, 1),
        EndDate = new DateOnly(2023, 10, 2),
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `GetExportsRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## ExternalConsolidatedRemit V1
<details><summary><code>client.ExternalConsolidatedRemit.V1.<a href="/src/Candid.Net/ExternalConsolidatedRemit/V1/V1Client.cs">GetEraPaymentsAsync</a>(consolidatedRemitId) -> WithRawResponseTask&lt;ExternalConsolidatedRemitEraPaymentsResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Returns metadata for every ERA payment (835 transaction set) associated with a
consolidated remit, including the source ERA document for each, and indicates which ERA
payment is currently elected as primary.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.ExternalConsolidatedRemit.V1.GetEraPaymentsAsync(
    "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32"
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**consolidatedRemitId:** `string` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.ExternalConsolidatedRemit.V1.<a href="/src/Candid.Net/ExternalConsolidatedRemit/V1/V1Client.cs">GetTransactionsAsync</a>(consolidatedRemitId, GetExternalConsolidatedRemitTransactionsRequest { ... }) -> WithRawResponseTask&lt;ExternalConsolidatedRemitTransactionPage&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Paginated, combined list of InsurancePayment and InsuranceAdjustment transactions posted
from a consolidated remit's ERA payments - covering service-payment-driven and
payment-bundle-driven activity of both kinds, and both the posted and voided sides of each
(see is_void). Each item is discriminated by type; fields common to both transaction types
are always present alongside the type-specific ones. One combined, single-cursor
pagination stream rather than two separate endpoints - filter to a single type with
transaction_type if you only care about one.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.ExternalConsolidatedRemit.V1.GetTransactionsAsync(
    "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
    new GetExternalConsolidatedRemitTransactionsRequest()
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**consolidatedRemitId:** `string` 
    
</dd>
</dl>

<dl>
<dd>

**request:** `GetExternalConsolidatedRemitTransactionsRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## ExternalPaymentAccountConfig V1
<details><summary><code>client.ExternalPaymentAccountConfig.V1.<a href="/src/Candid.Net/ExternalPaymentAccountConfig/V1/V1Client.cs">GetMultiAsync</a>(GetExternalPaymentAccountConfigsRequest { ... }) -> WithRawResponseTask&lt;ExternalPaymentAccountConfigPage&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.ExternalPaymentAccountConfig.V1.GetMultiAsync(
    new GetExternalPaymentAccountConfigsRequest()
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `GetExternalPaymentAccountConfigsRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## FeeSchedules V3
<details><summary><code>client.FeeSchedules.V3.<a href="/src/Candid.Net/FeeSchedules/V3/V3Client.cs">GetMatchAsync</a>(serviceLineId) -> WithRawResponseTask&lt;MatchResult?&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Gets the rate that matches a service line.  No result means no rate exists matching the service line's dimensions.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.FeeSchedules.V3.GetMatchAsync("d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**serviceLineId:** `string` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.FeeSchedules.V3.<a href="/src/Candid.Net/FeeSchedules/V3/V3Client.cs">TestMatchAsync</a>(serviceLineId, rateId) -> WithRawResponseTask&lt;MatchTestResult&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Tests a service line against a rate to see if it matches.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.FeeSchedules.V3.TestMatchAsync(
    "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
    "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32"
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**serviceLineId:** `string` 
    
</dd>
</dl>

<dl>
<dd>

**rateId:** `string` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.FeeSchedules.V3.<a href="/src/Candid.Net/FeeSchedules/V3/V3Client.cs">BatchMatchAsync</a>(IEnumerable&lt;BatchMatchPoint&gt; { ... }) -> WithRawResponseTask&lt;IEnumerable&lt;BatchMatchResult&gt;&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Gets the rate that matches each of a list of dimension points, using the same matching as the service line match endpoint.
Useful for showing rates before a service line exists in Candid.

Results are returned in request order, one per point. A point with no matching rate has a null `match`.

An omitted optional dimension only matches rates that have no restriction on that dimension. CPT codes are matched
case-insensitively, and ZIP codes are matched on their first 5 digits.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.FeeSchedules.V3.BatchMatchAsync(
    new List<BatchMatchPoint>()
    {
        new BatchMatchPoint
        {
            PayerUuid = "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
            OrganizationBillingProviderId = "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
            CptCode = "cpt_code",
            DateOfService = new DateOnly(2023, 1, 15),
        },
        new BatchMatchPoint
        {
            PayerUuid = "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
            OrganizationBillingProviderId = "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
            CptCode = "cpt_code",
            DateOfService = new DateOnly(2023, 1, 15),
        },
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `IEnumerable<BatchMatchPoint>` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.FeeSchedules.V3.<a href="/src/Candid.Net/FeeSchedules/V3/V3Client.cs">GetMultiAsync</a>(GetMultiRequest { ... }) -> WithRawResponseTask&lt;RatesPage&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Gets a list of dimensions with their rates. The rates returned will always be the most recent versions of those rates.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.FeeSchedules.V3.GetMultiAsync(new GetMultiRequest());
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `GetMultiRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.FeeSchedules.V3.<a href="/src/Candid.Net/FeeSchedules/V3/V3Client.cs">GetUniqueValuesForDimensionAsync</a>(GetUniqueDimensionValuesRequest { ... }) -> WithRawResponseTask&lt;DimensionsPage&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Gets unique values for a dimension based on other selection criteria. The response is a list of dimensions with your criteria and the unique values populated. This API is useful for driving pivots on dimension values.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.FeeSchedules.V3.GetUniqueValuesForDimensionAsync(
    new GetUniqueDimensionValuesRequest { PivotDimension = DimensionName.PayerUuid }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `GetUniqueDimensionValuesRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.FeeSchedules.V3.<a href="/src/Candid.Net/FeeSchedules/V3/V3Client.cs">GetRateHistoryAsync</a>(rateId) -> WithRawResponseTask&lt;IEnumerable&lt;Rate&gt;&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Gets every version of a rate.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.FeeSchedules.V3.GetRateHistoryAsync("d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**rateId:** `string` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.FeeSchedules.V3.<a href="/src/Candid.Net/FeeSchedules/V3/V3Client.cs">UploadFeeScheduleAsync</a>(FeeScheduleUploadRequest { ... }) -> WithRawResponseTask&lt;IEnumerable&lt;Rate&gt;&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Uploads a new fee schedule.

Each rate may either be totally new as qualified by its dimensions or a new version for an existing rate.

If adding a new version to an existing rate, the rate must be posted with the next version number (previous version + 1) or a EntityConflictError will
be returned.

Use the dry run flag to discover already existing rates and to run validations.  If validations for any rate fail, no rates will
be saved to the system.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.FeeSchedules.V3.UploadFeeScheduleAsync(
    new FeeScheduleUploadRequest
    {
        DryRun = true,
        Rates = new List<RateUpload>()
        {
            new RateUpload(
                new RateUpload.NewRate(
                    new NewRate
                    {
                        Dimensions = new Dimensions
                        {
                            PayerUuid = "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
                            OrganizationBillingProviderId = "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
                            States = new HashSet<State>() { State.Aa },
                            ZipCodes = new HashSet<string>() { "zip_codes" },
                            LicenseTypes =
                                new HashSet<global::Candid.Net.OrganizationProviders.V2.LicenseType>()
                                {
                                    global::Candid.Net.OrganizationProviders.V2.LicenseType.Md,
                                },
                            FacilityTypeCodes = new HashSet<FacilityTypeCode>()
                            {
                                FacilityTypeCode.Pharmacy,
                            },
                            NetworkTypes = new HashSet<global::Candid.Net.Commons.NetworkType>()
                            {
                                global::Candid.Net.Commons.NetworkType.Ppo,
                            },
                            PayerPlanGroupIds = new HashSet<string>()
                            {
                                "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
                            },
                            CptCode = "cpt_code",
                            Modifiers = new HashSet<ProcedureModifier>() { ProcedureModifier.Av },
                        },
                        Entries = new List<RateEntry>()
                        {
                            new RateEntry
                            {
                                StartDate = new DateOnly(2023, 1, 15),
                                RateCents = 1,
                                IsDeactivated = true,
                            },
                            new RateEntry
                            {
                                StartDate = new DateOnly(2023, 1, 15),
                                RateCents = 1,
                                IsDeactivated = true,
                            },
                        },
                    }
                )
            ),
            new RateUpload(
                new RateUpload.NewRate(
                    new NewRate
                    {
                        Dimensions = new Dimensions
                        {
                            PayerUuid = "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
                            OrganizationBillingProviderId = "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
                            States = new HashSet<State>() { State.Aa },
                            ZipCodes = new HashSet<string>() { "zip_codes" },
                            LicenseTypes =
                                new HashSet<global::Candid.Net.OrganizationProviders.V2.LicenseType>()
                                {
                                    global::Candid.Net.OrganizationProviders.V2.LicenseType.Md,
                                },
                            FacilityTypeCodes = new HashSet<FacilityTypeCode>()
                            {
                                FacilityTypeCode.Pharmacy,
                            },
                            NetworkTypes = new HashSet<global::Candid.Net.Commons.NetworkType>()
                            {
                                global::Candid.Net.Commons.NetworkType.Ppo,
                            },
                            PayerPlanGroupIds = new HashSet<string>()
                            {
                                "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
                            },
                            CptCode = "cpt_code",
                            Modifiers = new HashSet<ProcedureModifier>() { ProcedureModifier.Av },
                        },
                        Entries = new List<RateEntry>()
                        {
                            new RateEntry
                            {
                                StartDate = new DateOnly(2023, 1, 15),
                                RateCents = 1,
                                IsDeactivated = true,
                            },
                            new RateEntry
                            {
                                StartDate = new DateOnly(2023, 1, 15),
                                RateCents = 1,
                                IsDeactivated = true,
                            },
                        },
                    }
                )
            ),
        },
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `FeeScheduleUploadRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.FeeSchedules.V3.<a href="/src/Candid.Net/FeeSchedules/V3/V3Client.cs">DeleteRateAsync</a>(rateId, version) -> WithRawResponseTask</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Soft deletes a rate from the system.  Only the most recent version of a rate can be deleted.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.FeeSchedules.V3.DeleteRateAsync("d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32", 1);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**rateId:** `string` 
    
</dd>
</dl>

<dl>
<dd>

**version:** `int` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.FeeSchedules.V3.<a href="/src/Candid.Net/FeeSchedules/V3/V3Client.cs">GetPayerThresholdsDefaultAsync</a>() -> WithRawResponseTask&lt;PayerThreshold&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Gets the default payer threshold
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.FeeSchedules.V3.GetPayerThresholdsDefaultAsync();
```
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.FeeSchedules.V3.<a href="/src/Candid.Net/FeeSchedules/V3/V3Client.cs">GetPayerThresholdsAsync</a>(PayerThresholdGetRequest { ... }) -> WithRawResponseTask&lt;PayerThresholdsPage&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Gets a list of payers and thresholds by their uuids
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.FeeSchedules.V3.GetPayerThresholdsAsync(
    new PayerThresholdGetRequest { PayerUuids = ["d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32"] }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `PayerThresholdGetRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.FeeSchedules.V3.<a href="/src/Candid.Net/FeeSchedules/V3/V3Client.cs">SetPayerThresholdAsync</a>(payerUuid, PayerThreshold { ... }) -> WithRawResponseTask&lt;PayerThreshold&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Sets the threshold information for a payer
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.FeeSchedules.V3.SetPayerThresholdAsync(
    "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
    new PayerThreshold { DisablePaidIncorrectly = true }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**payerUuid:** `string` 
    
</dd>
</dl>

<dl>
<dd>

**request:** `PayerThreshold` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.FeeSchedules.V3.<a href="/src/Candid.Net/FeeSchedules/V3/V3Client.cs">HardDeleteRatesAsync</a>(OptionalDimensions { ... }) -> WithRawResponseTask&lt;int&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Hard deletes rates from the system that match the provided dimensions.  This is a destructive operation and cannot be undone.  If an empty dimensions object is provided, all rates will be hard deleted.  The maximum number of rates this API will delete at a time is 10000.  Returns the number of rates deleted and if that number is the maximum, the caller should call this API again to continue deleting rates.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.FeeSchedules.V3.HardDeleteRatesAsync(
    new OptionalDimensions
    {
        States = new HashSet<State>() { State.Aa },
        ZipCodes = new HashSet<string>() { "zip_codes" },
        LicenseTypes = new HashSet<global::Candid.Net.OrganizationProviders.V2.LicenseType>()
        {
            global::Candid.Net.OrganizationProviders.V2.LicenseType.Md,
        },
        FacilityTypeCodes = new HashSet<FacilityTypeCode>() { FacilityTypeCode.Pharmacy },
        NetworkTypes = new HashSet<global::Candid.Net.Commons.NetworkType>()
        {
            global::Candid.Net.Commons.NetworkType.Ppo,
        },
        PayerPlanGroupIds = new HashSet<string>() { "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32" },
        Modifiers = new HashSet<ProcedureModifier>() { ProcedureModifier.Av },
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `OptionalDimensions` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.FeeSchedules.V3.<a href="/src/Candid.Net/FeeSchedules/V3/V3Client.cs">HardDeleteRatesByIdsAsync</a>(HardDeleteRatesByIdsRequest { ... }) -> WithRawResponseTask&lt;int&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Hard deletes specific rates from the system by their IDs. This is a destructive operation and cannot be undone. Limited to 100 rate IDs maximum per request. For bulk deletion of more than 100 rates, use the hard_delete_rates endpoint with dimension filters. Returns the number of rates deleted.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.FeeSchedules.V3.HardDeleteRatesByIdsAsync(
    new HardDeleteRatesByIdsRequest
    {
        RateIds = new List<string>()
        {
            "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
            "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
        },
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `HardDeleteRatesByIdsRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Guarantor V1
<details><summary><code>client.Guarantor.V1.<a href="/src/Candid.Net/Guarantor/V1/V1Client.cs">CreateAsync</a>(encounterId, GuarantorCreate { ... }) -> WithRawResponseTask&lt;Guarantor&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Creates a new guarantor and returns the newly created Guarantor object.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Guarantor.V1.CreateAsync(
    "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
    new GuarantorCreate
    {
        FirstName = "first_name",
        LastName = "last_name",
        ExternalId = "external_id",
        Address = new StreetAddressShortZip
        {
            Address1 = "address1",
            City = "city",
            State = State.Aa,
            ZipCode = "zip_code",
        },
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**encounterId:** `string` 
    
</dd>
</dl>

<dl>
<dd>

**request:** `GuarantorCreate` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Guarantor.V1.<a href="/src/Candid.Net/Guarantor/V1/V1Client.cs">GetAsync</a>(guarantorId) -> WithRawResponseTask&lt;Guarantor&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieves a guarantor by its `guarantor_id`.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Guarantor.V1.GetAsync("d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**guarantorId:** `string` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Guarantor.V1.<a href="/src/Candid.Net/Guarantor/V1/V1Client.cs">UpdateAsync</a>(guarantorId, GuarantorUpdate { ... }) -> WithRawResponseTask&lt;Guarantor&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Updates a guarantor by its `guarantor_id`.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Guarantor.V1.UpdateAsync(
    "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
    new GuarantorUpdate()
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**guarantorId:** `string` 
    
</dd>
</dl>

<dl>
<dd>

**request:** `GuarantorUpdate` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## HealthCareCodeInformation V1
<details><summary><code>client.HealthCareCodeInformation.V1.<a href="/src/Candid.Net/HealthCareCodeInformation/V1/V1Client.cs">UpdateAsync</a>(encounterId, HealthCareCodeInformationUpdate { ... }) -> WithRawResponseTask&lt;HealthCareCodeInformationGetAllResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.HealthCareCodeInformation.V1.UpdateAsync(
    "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
    new HealthCareCodeInformationUpdate()
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**encounterId:** `string` 
    
</dd>
</dl>

<dl>
<dd>

**request:** `HealthCareCodeInformationUpdate` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.HealthCareCodeInformation.V1.<a href="/src/Candid.Net/HealthCareCodeInformation/V1/V1Client.cs">GetAllForEncounterAsync</a>(encounterId) -> WithRawResponseTask&lt;HealthCareCodeInformationGetAllResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.HealthCareCodeInformation.V1.GetAllForEncounterAsync(
    "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32"
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**encounterId:** `string` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## ImportInvoice V1
<details><summary><code>client.ImportInvoice.V1.<a href="/src/Candid.Net/ImportInvoice/V1/V1Client.cs">ImportInvoiceAsync</a>(CreateImportInvoiceRequest { ... }) -> WithRawResponseTask&lt;ImportInvoice&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Import an existing invoice from a third party service to reflect state in Candid.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.ImportInvoice.V1.ImportInvoiceAsync(
    new CreateImportInvoiceRequest
    {
        ExternalPaymentAccountConfigId = "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
        PatientExternalId = "patient_external_id",
        ExternalCustomerIdentifier = "external_customer_identifier",
        Items = new List<InvoiceItemCreate>()
        {
            new InvoiceItemCreate
            {
                Attribution = new InvoiceItemAttributionCreate(
                    new InvoiceItemAttributionCreate.ServiceLineId(
                        "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32"
                    )
                ),
                AmountCents = 1,
            },
            new InvoiceItemCreate
            {
                Attribution = new InvoiceItemAttributionCreate(
                    new InvoiceItemAttributionCreate.ServiceLineId(
                        "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32"
                    )
                ),
                AmountCents = 1,
            },
        },
        Status = global::Candid.Net.Invoices.V2.InvoiceStatus.Draft,
        ExternalIdentifier = "external_identifier",
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `CreateImportInvoiceRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.ImportInvoice.V1.<a href="/src/Candid.Net/ImportInvoice/V1/V1Client.cs">GetMultiAsync</a>(SearchImportedInvoicesRequest { ... }) -> WithRawResponseTask&lt;ImportInvoicesPage&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Returns all Invoices for the authenticated user's organization with all filters applied.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.ImportInvoice.V1.GetMultiAsync(new SearchImportedInvoicesRequest());
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `SearchImportedInvoicesRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.ImportInvoice.V1.<a href="/src/Candid.Net/ImportInvoice/V1/V1Client.cs">GetAsync</a>(invoiceId) -> WithRawResponseTask&lt;ImportInvoice&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve and view an import invoice
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.ImportInvoice.V1.GetAsync("d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**invoiceId:** `string` — InvoiceId to be returned
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.ImportInvoice.V1.<a href="/src/Candid.Net/ImportInvoice/V1/V1Client.cs">UpdateAsync</a>(invoiceId, ImportInvoiceUpdateRequest { ... }) -> WithRawResponseTask&lt;ImportInvoice&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Update the information on the imported invoice
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.ImportInvoice.V1.UpdateAsync(
    "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
    new ImportInvoiceUpdateRequest()
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**invoiceId:** `string` 
    
</dd>
</dl>

<dl>
<dd>

**request:** `ImportInvoiceUpdateRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## InsuranceAdjudications V1
<details><summary><code>client.InsuranceAdjudications.V1.<a href="/src/Candid.Net/InsuranceAdjudications/V1/V1Client.cs">GetAsync</a>(insuranceAdjudicationId) -> WithRawResponseTask&lt;InsuranceAdjudication&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieves a previously created insurance adjudication by its `insurance_adjudication_id`.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.InsuranceAdjudications.V1.GetAsync("d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**insuranceAdjudicationId:** `string` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## InsuranceRefunds V1
<details><summary><code>client.InsuranceRefunds.V1.<a href="/src/Candid.Net/InsuranceRefunds/V1/V1Client.cs">GetMultiAsync</a>(GetMultiInsuranceRefundsRequest { ... }) -> WithRawResponseTask&lt;InsuranceRefundsPage&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Returns all insurance refunds satisfying the search criteria AND whose organization_id matches
the current organization_id of the authenticated user.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.InsuranceRefunds.V1.GetMultiAsync(new GetMultiInsuranceRefundsRequest());
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `GetMultiInsuranceRefundsRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.InsuranceRefunds.V1.<a href="/src/Candid.Net/InsuranceRefunds/V1/V1Client.cs">GetAsync</a>(insuranceRefundId) -> WithRawResponseTask&lt;InsuranceRefund&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieves a previously created insurance refund by its `insurance_refund_id`.
If the refund does not exist, a `403` will be thrown.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.InsuranceRefunds.V1.GetAsync("d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**insuranceRefundId:** `string` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.InsuranceRefunds.V1.<a href="/src/Candid.Net/InsuranceRefunds/V1/V1Client.cs">CreateAsync</a>(InsuranceRefundCreate { ... }) -> WithRawResponseTask&lt;InsuranceRefund&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Deprecated: insurance refunds should come from the payer's ERA, so that every insurance allocation is linked
to the ERA service payment it records. This endpoint will be removed in a future release.

Creates a new insurance refund record and returns the newly created `InsuranceRefund` object.
The allocations can describe whether the refund is being applied toward a specific service line,
claim, or billing provider.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.InsuranceRefunds.V1.CreateAsync(
    new InsuranceRefundCreate
    {
        PayerIdentifier = new PayerIdentifier(
            new PayerIdentifier.PayerInfo(
                new PayerInfo { PayerId = "payer_id", PayerName = "payer_name" }
            )
        ),
        AmountCents = 1,
        Allocations = new List<AllocationCreate>()
        {
            new AllocationCreate
            {
                AmountCents = 1,
                Target = new AllocationTargetCreate(
                    new AllocationTargetCreate.ServiceLineById(
                        "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32"
                    )
                ),
            },
            new AllocationCreate
            {
                AmountCents = 1,
                Target = new AllocationTargetCreate(
                    new AllocationTargetCreate.ServiceLineById(
                        "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32"
                    )
                ),
            },
        },
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `InsuranceRefundCreate` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.InsuranceRefunds.V1.<a href="/src/Candid.Net/InsuranceRefunds/V1/V1Client.cs">UpdateAsync</a>(insuranceRefundId, InsuranceRefundUpdate { ... }) -> WithRawResponseTask&lt;InsuranceRefund&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Updates the patient refund record matching the provided insurance_refund_id. If updating the refund amount,
then the allocations must be appropriately updated as well.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.InsuranceRefunds.V1.UpdateAsync(
    "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
    new InsuranceRefundUpdate()
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**insuranceRefundId:** `string` 
    
</dd>
</dl>

<dl>
<dd>

**request:** `InsuranceRefundUpdate` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.InsuranceRefunds.V1.<a href="/src/Candid.Net/InsuranceRefunds/V1/V1Client.cs">DeleteAsync</a>(insuranceRefundId) -> WithRawResponseTask</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Deprecated: deleting insurance refunds is not supported, and this endpoint will be removed in a future release.

Deletes the insurance refund record matching the provided `insurance_refund_id`.
If the matching record's organization_id does not match the authenticated user's
current organization_id, then a response code of `403` will be returned.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.InsuranceRefunds.V1.DeleteAsync("d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**insuranceRefundId:** `string` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## MedicationDispense V1
<details><summary><code>client.MedicationDispense.V1.<a href="/src/Candid.Net/MedicationDispense/V1/V1Client.cs">CreateAsync</a>(MedicationDispenseCreate { ... }) -> WithRawResponseTask&lt;Encounter&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.MedicationDispense.V1.CreateAsync(
    new MedicationDispenseCreate
    {
        MedicationDispenseExternalId = "medication_dispense_external_id",
        PatientExternalId = "patient_external_id",
        ProcedureCode = "procedure_code",
        Quantity = "quantity",
        Units = ServiceLineUnits.Mj,
        DateOfService = new DateOnly(2023, 1, 15),
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `MedicationDispenseCreate` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## NonInsurancePayerPayments V1
<details><summary><code>client.NonInsurancePayerPayments.V1.<a href="/src/Candid.Net/NonInsurancePayerPayments/V1/V1Client.cs">GetMultiAsync</a>(GetMultiNonInsurancePayerPaymentRequest { ... }) -> WithRawResponseTask&lt;NonInsurancePayerPaymentsPage&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Returns all non-insurance payer payments
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.NonInsurancePayerPayments.V1.GetMultiAsync(
    new GetMultiNonInsurancePayerPaymentRequest()
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `GetMultiNonInsurancePayerPaymentRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.NonInsurancePayerPayments.V1.<a href="/src/Candid.Net/NonInsurancePayerPayments/V1/V1Client.cs">GetAsync</a>(nonInsurancePayerPaymentId) -> WithRawResponseTask&lt;NonInsurancePayerPayment&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieves a previously created non-insurance payer payment by its `non_insurance_payer_payment_id`.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.NonInsurancePayerPayments.V1.GetAsync("d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**nonInsurancePayerPaymentId:** `string` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.NonInsurancePayerPayments.V1.<a href="/src/Candid.Net/NonInsurancePayerPayments/V1/V1Client.cs">CreateAsync</a>(NonInsurancePayerPaymentCreate { ... }) -> WithRawResponseTask&lt;NonInsurancePayerPayment&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.NonInsurancePayerPayments.V1.CreateAsync(
    new NonInsurancePayerPaymentCreate
    {
        NonInsurancePayerId = "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
        AmountCents = 1,
        Allocations = new List<AllocationCreate>()
        {
            new AllocationCreate
            {
                AmountCents = 1,
                Target = new AllocationTargetCreate(
                    new AllocationTargetCreate.ServiceLineById(
                        "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32"
                    )
                ),
            },
            new AllocationCreate
            {
                AmountCents = 1,
                Target = new AllocationTargetCreate(
                    new AllocationTargetCreate.ServiceLineById(
                        "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32"
                    )
                ),
            },
        },
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `NonInsurancePayerPaymentCreate` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.NonInsurancePayerPayments.V1.<a href="/src/Candid.Net/NonInsurancePayerPayments/V1/V1Client.cs">UpdateAsync</a>(nonInsurancePayerPaymentId, UpdateNonInsurancePayerPaymentRequest { ... }) -> WithRawResponseTask&lt;NonInsurancePayerPayment&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.NonInsurancePayerPayments.V1.UpdateAsync(
    "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
    new UpdateNonInsurancePayerPaymentRequest()
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**nonInsurancePayerPaymentId:** `string` 
    
</dd>
</dl>

<dl>
<dd>

**request:** `UpdateNonInsurancePayerPaymentRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.NonInsurancePayerPayments.V1.<a href="/src/Candid.Net/NonInsurancePayerPayments/V1/V1Client.cs">DeleteAsync</a>(nonInsurancePayerPaymentId) -> WithRawResponseTask</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Deletes the non-insurance payer payment record matching the provided `non_insurance_payer_payment_id`.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.NonInsurancePayerPayments.V1.DeleteAsync("d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**nonInsurancePayerPaymentId:** `string` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## NonInsurancePayerRefunds V1
<details><summary><code>client.NonInsurancePayerRefunds.V1.<a href="/src/Candid.Net/NonInsurancePayerRefunds/V1/V1Client.cs">GetMultiAsync</a>(GetMultiNonInsurancePayerRefundsRequest { ... }) -> WithRawResponseTask&lt;NonInsurancePayerRefundsPage&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Returns all non-insurance payer refunds satisfying the search criteria
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.NonInsurancePayerRefunds.V1.GetMultiAsync(
    new GetMultiNonInsurancePayerRefundsRequest()
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `GetMultiNonInsurancePayerRefundsRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.NonInsurancePayerRefunds.V1.<a href="/src/Candid.Net/NonInsurancePayerRefunds/V1/V1Client.cs">GetAsync</a>(nonInsurancePayerRefundId) -> WithRawResponseTask&lt;NonInsurancePayerRefund&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieves a previously created non-insurance payer refund by its `non_insurance_payer_refund_id`.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.NonInsurancePayerRefunds.V1.GetAsync("d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**nonInsurancePayerRefundId:** `string` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.NonInsurancePayerRefunds.V1.<a href="/src/Candid.Net/NonInsurancePayerRefunds/V1/V1Client.cs">CreateAsync</a>(NonInsurancePayerRefundCreate { ... }) -> WithRawResponseTask&lt;NonInsurancePayerRefund&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Creates a new non-insurance payer refund record and returns the newly created `NonInsurancePayerRefund` object.
The allocations can describe whether the refund is being applied toward a specific service line,
claim, or billing provider.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.NonInsurancePayerRefunds.V1.CreateAsync(
    new NonInsurancePayerRefundCreate
    {
        NonInsurancePayerId = "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
        AmountCents = 1,
        Allocations = new List<AllocationCreate>()
        {
            new AllocationCreate
            {
                AmountCents = 1,
                Target = new AllocationTargetCreate(
                    new AllocationTargetCreate.ServiceLineById(
                        "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32"
                    )
                ),
            },
            new AllocationCreate
            {
                AmountCents = 1,
                Target = new AllocationTargetCreate(
                    new AllocationTargetCreate.ServiceLineById(
                        "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32"
                    )
                ),
            },
        },
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `NonInsurancePayerRefundCreate` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.NonInsurancePayerRefunds.V1.<a href="/src/Candid.Net/NonInsurancePayerRefunds/V1/V1Client.cs">UpdateAsync</a>(nonInsurancePayerRefundId, NonInsurancePayerRefundUpdate { ... }) -> WithRawResponseTask&lt;NonInsurancePayerRefund&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Updates the non-insurance payer refund record matching the provided non_insurance_payer_refund_id. If updating the refund amount,
then the allocations must be appropriately updated as well.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.NonInsurancePayerRefunds.V1.UpdateAsync(
    "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
    new NonInsurancePayerRefundUpdate()
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**nonInsurancePayerRefundId:** `string` 
    
</dd>
</dl>

<dl>
<dd>

**request:** `NonInsurancePayerRefundUpdate` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.NonInsurancePayerRefunds.V1.<a href="/src/Candid.Net/NonInsurancePayerRefunds/V1/V1Client.cs">DeleteAsync</a>(nonInsurancePayerRefundId) -> WithRawResponseTask</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Deletes the non-insurance payer refund record matching the provided `non_insurance_payer_refund_id`.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.NonInsurancePayerRefunds.V1.DeleteAsync("d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**nonInsurancePayerRefundId:** `string` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## NonInsurancePayers V1
<details><summary><code>client.NonInsurancePayers.V1.<a href="/src/Candid.Net/NonInsurancePayers/V1/V1Client.cs">CreateAsync</a>(CreateNonInsurancePayerRequest { ... }) -> WithRawResponseTask&lt;NonInsurancePayer&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.NonInsurancePayers.V1.CreateAsync(
    new CreateNonInsurancePayerRequest { Name = "name" }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `CreateNonInsurancePayerRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.NonInsurancePayers.V1.<a href="/src/Candid.Net/NonInsurancePayers/V1/V1Client.cs">ToggleEnablementAsync</a>(nonInsurancePayerId, ToggleNonInsurancePayerEnablementRequest { ... }) -> WithRawResponseTask&lt;NonInsurancePayer&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.NonInsurancePayers.V1.ToggleEnablementAsync(
    "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
    new ToggleNonInsurancePayerEnablementRequest { Enabled = true }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**nonInsurancePayerId:** `string` 
    
</dd>
</dl>

<dl>
<dd>

**request:** `ToggleNonInsurancePayerEnablementRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.NonInsurancePayers.V1.<a href="/src/Candid.Net/NonInsurancePayers/V1/V1Client.cs">GetMultiAsync</a>(GetMultiNonInsurancePayersRequest { ... }) -> WithRawResponseTask&lt;NonInsurancePayerPage&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.NonInsurancePayers.V1.GetMultiAsync(new GetMultiNonInsurancePayersRequest());
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `GetMultiNonInsurancePayersRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.NonInsurancePayers.V1.<a href="/src/Candid.Net/NonInsurancePayers/V1/V1Client.cs">GetCategoriesAsync</a>(GetNonInsurancePayersCategoriesRequest { ... }) -> WithRawResponseTask&lt;NonInsurancePayerCategoriesPage&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Returns a paginated list of all non-insurance payer categories.

Non-insurance payer categories are simply strings and are not stored as a
separate object in Candid. They are created when added to at least one
non-insurance payer's `category` field and are deleted when there are no
longer any non-insurance payers that contain them.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.NonInsurancePayers.V1.GetCategoriesAsync(new GetNonInsurancePayersCategoriesRequest());
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `GetNonInsurancePayersCategoriesRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.NonInsurancePayers.V1.<a href="/src/Candid.Net/NonInsurancePayers/V1/V1Client.cs">GetAsync</a>(nonInsurancePayerId, GetNonInsurancePayerRequest { ... }) -> WithRawResponseTask&lt;NonInsurancePayer&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.NonInsurancePayers.V1.GetAsync(
    "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
    new GetNonInsurancePayerRequest()
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**nonInsurancePayerId:** `string` 
    
</dd>
</dl>

<dl>
<dd>

**request:** `GetNonInsurancePayerRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.NonInsurancePayers.V1.<a href="/src/Candid.Net/NonInsurancePayers/V1/V1Client.cs">UpdateAsync</a>(nonInsurancePayerId, NonInsurancePayerUpdateRequest { ... }) -> WithRawResponseTask&lt;NonInsurancePayer&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.NonInsurancePayers.V1.UpdateAsync(
    "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
    new NonInsurancePayerUpdateRequest()
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**nonInsurancePayerId:** `string` 
    
</dd>
</dl>

<dl>
<dd>

**request:** `NonInsurancePayerUpdateRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.NonInsurancePayers.V1.<a href="/src/Candid.Net/NonInsurancePayers/V1/V1Client.cs">DeleteAsync</a>(nonInsurancePayerId) -> WithRawResponseTask</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.NonInsurancePayers.V1.DeleteAsync("d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**nonInsurancePayerId:** `string` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## OrganizationProviders V3
<details><summary><code>client.OrganizationProviders.V3.<a href="/src/Candid.Net/OrganizationProviders/V3/V3Client.cs">GetAsync</a>(organizationProviderId) -> WithRawResponseTask&lt;OrganizationProviderV2&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.OrganizationProviders.V3.GetAsync("965A563A-0285-4910-9569-E3739C0F6EAB");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**organizationProviderId:** `string` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.OrganizationProviders.V3.<a href="/src/Candid.Net/OrganizationProviders/V3/V3Client.cs">GetMultiAsync</a>(GetAllOrganizationProvidersRequestV2 { ... }) -> WithRawResponseTask&lt;OrganizationProviderPageV2&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.OrganizationProviders.V3.GetMultiAsync(
    new GetAllOrganizationProvidersRequestV2
    {
        Limit = 100,
        SearchTerm = "john",
        Npi = "1234567890",
        IsRendering = true,
        IsBilling = true,
        PageToken = "eyJ0b2tlbiI6IjEiLCJwYWdlX3Rva2VuIjoiMiJ9",
        Sort = OrganizationProviderSortOptions.ProviderNameAsc,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `GetAllOrganizationProvidersRequestV2` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.OrganizationProviders.V3.<a href="/src/Candid.Net/OrganizationProviders/V3/V3Client.cs">CreateAsync</a>(OrganizationProviderCreateV2 { ... }) -> WithRawResponseTask&lt;OrganizationProviderV2&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.OrganizationProviders.V3.CreateAsync(
    new OrganizationProviderCreateV2
    {
        Npi = "npi",
        IsRendering = true,
        IsBilling = true,
        ProviderType = ProviderType.Individual,
        LicenseType = global::Candid.Net.OrganizationProviders.V2.LicenseType.Md,
        Qualifications = new List<IdentifierCreate>()
        {
            new IdentifierCreate
            {
                IdentifierCode = IdentifierCode.Mcr,
                IdentifierValue = new IdentifierValue(
                    new IdentifierValue.MedicareProviderIdentifier(
                        new MedicareProviderIdentifier
                        {
                            State = State.Aa,
                            ProviderNumber = "provider_number",
                        }
                    )
                ),
            },
            new IdentifierCreate
            {
                IdentifierCode = IdentifierCode.Mcr,
                IdentifierValue = new IdentifierValue(
                    new IdentifierValue.MedicareProviderIdentifier(
                        new MedicareProviderIdentifier
                        {
                            State = State.Aa,
                            ProviderNumber = "provider_number",
                        }
                    )
                ),
            },
        },
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `OrganizationProviderCreateV2` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.OrganizationProviders.V3.<a href="/src/Candid.Net/OrganizationProviders/V3/V3Client.cs">UpdateAsync</a>(organizationProviderId, OrganizationProviderUpdateV2 { ... }) -> WithRawResponseTask&lt;OrganizationProviderV2&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.OrganizationProviders.V3.UpdateAsync(
    "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
    new OrganizationProviderUpdateV2()
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**organizationProviderId:** `string` 
    
</dd>
</dl>

<dl>
<dd>

**request:** `OrganizationProviderUpdateV2` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.OrganizationProviders.V3.<a href="/src/Candid.Net/OrganizationProviders/V3/V3Client.cs">ListAttachmentsAsync</a>(organizationProviderId) -> WithRawResponseTask&lt;IEnumerable&lt;ProviderAttachment&gt;&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.OrganizationProviders.V3.ListAttachmentsAsync("d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**organizationProviderId:** `string` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.OrganizationProviders.V3.<a href="/src/Candid.Net/OrganizationProviders/V3/V3Client.cs">DownloadAttachmentAsync</a>(DownloadProviderAttachmentRequest { ... }) -> WithRawResponseTask&lt;ProviderAttachmentResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.OrganizationProviders.V3.DownloadAttachmentAsync(
    new DownloadProviderAttachmentRequest { AttachmentId = "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32" }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `DownloadProviderAttachmentRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.OrganizationProviders.V3.<a href="/src/Candid.Net/OrganizationProviders/V3/V3Client.cs">DeleteAttachmentAsync</a>(attachmentId) -> WithRawResponseTask</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.OrganizationProviders.V3.DeleteAttachmentAsync("d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**attachmentId:** `string` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## OrganizationServiceFacilities V2
<details><summary><code>client.OrganizationServiceFacilities.V2.<a href="/src/Candid.Net/OrganizationServiceFacilities/V2/V2Client.cs">GetAsync</a>(organizationServiceFacilityId) -> WithRawResponseTask&lt;OrganizationServiceFacility&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.OrganizationServiceFacilities.V2.GetAsync("d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**organizationServiceFacilityId:** `string` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.OrganizationServiceFacilities.V2.<a href="/src/Candid.Net/OrganizationServiceFacilities/V2/V2Client.cs">GetMultiAsync</a>(GetAllOrganizationServiceFacilitiesRequest { ... }) -> WithRawResponseTask&lt;OrganizationServiceFacilityPage&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.OrganizationServiceFacilities.V2.GetMultiAsync(
    new GetAllOrganizationServiceFacilitiesRequest
    {
        Limit = 100,
        Name = "Test Service Facility",
        PageToken = "eyJ0b2tlbiI6IjEiLCJwYWdlX3Rva2VuIjoiMiJ9",
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `GetAllOrganizationServiceFacilitiesRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.OrganizationServiceFacilities.V2.<a href="/src/Candid.Net/OrganizationServiceFacilities/V2/V2Client.cs">GetByExternalIdAsync</a>(externalId) -> WithRawResponseTask&lt;OrganizationServiceFacility&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Looks up a single organization service facility by its `external_id` field. This can be useful
for finding service facilities within Candid which are associated with service facilities in
an external system.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.OrganizationServiceFacilities.V2.GetByExternalIdAsync("external_id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**externalId:** `string` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.OrganizationServiceFacilities.V2.<a href="/src/Candid.Net/OrganizationServiceFacilities/V2/V2Client.cs">CreateAsync</a>(OrganizationServiceFacilityCreate { ... }) -> WithRawResponseTask&lt;OrganizationServiceFacility&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.OrganizationServiceFacilities.V2.CreateAsync(
    new OrganizationServiceFacilityCreate
    {
        Name = "Test Service Facility",
        Aliases = new List<string>() { "Test Service Facility Alias" },
        Description = "Test Service Facility Description",
        Status = ServiceFacilityStatus.Active,
        OperationalStatus = ServiceFacilityOperationalStatus.Closed,
        Mode = ServiceFacilityMode.Instance,
        Type = ServiceFacilityType.DiagnosticsOrTherapeuticsUnit,
        PhysicalType = ServiceFacilityPhysicalType.Site,
        Telecoms = new List<string>() { "555-555-5555" },
        Address = new StreetAddressLongZip
        {
            Address1 = "123 Main St",
            Address2 = "Apt 1",
            City = "New York",
            State = State.Ny,
            ZipCode = "10001",
            ZipPlusFourCode = "1234",
        },
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `OrganizationServiceFacilityCreate` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.OrganizationServiceFacilities.V2.<a href="/src/Candid.Net/OrganizationServiceFacilities/V2/V2Client.cs">UpdateAsync</a>(organizationServiceFacilityId, OrganizationServiceFacilityUpdate { ... }) -> WithRawResponseTask&lt;OrganizationServiceFacility&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.OrganizationServiceFacilities.V2.UpdateAsync(
    "30F55EE6-8C0E-43FC-A7FC-DAC00D5BF569",
    new OrganizationServiceFacilityUpdate
    {
        Name = "Test Service Facility",
        Aliases = new List<string>() { "Test Service Facility Alias" },
        Description = "Test Service Facility Description",
        Status = ServiceFacilityStatus.Active,
        OperationalStatus = ServiceFacilityOperationalStatus.Closed,
        Mode = ServiceFacilityMode.Instance,
        Type = ServiceFacilityType.DiagnosticsOrTherapeuticsUnit,
        PhysicalType = ServiceFacilityPhysicalType.Site,
        Telecoms = new List<string>() { "555-555-5555" },
        Address = new StreetAddressLongZip
        {
            Address1 = "123 Main St",
            Address2 = "Apt 1",
            City = "New York",
            State = State.Ny,
            ZipCode = "10001",
            ZipPlusFourCode = "1234",
        },
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**organizationServiceFacilityId:** `string` 
    
</dd>
</dl>

<dl>
<dd>

**request:** `OrganizationServiceFacilityUpdate` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.OrganizationServiceFacilities.V2.<a href="/src/Candid.Net/OrganizationServiceFacilities/V2/V2Client.cs">DeleteAsync</a>(organizationServiceFacilityId) -> WithRawResponseTask</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.OrganizationServiceFacilities.V2.DeleteAsync("30F55EE6-8C0E-43FC-A7FC-DAC00D5BF569");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**organizationServiceFacilityId:** `string` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## PatientAr V1
<details><summary><code>client.PatientAr.V1.<a href="/src/Candid.Net/PatientAr/V1/V1Client.cs">ListInventoryAsync</a>(GetInventoryRecordsRequest { ... }) -> WithRawResponseTask&lt;ListInventoryPagedResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve a list of inventory records based on the provided filters. Each inventory record provides the latest invoiceable status of the associated claim.
The response is paginated, and the `page_token` can be used to retrieve subsequent pages. Initial requests should not include `page_token`.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.PatientAr.V1.ListInventoryAsync(new GetInventoryRecordsRequest());
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `GetInventoryRecordsRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.PatientAr.V1.<a href="/src/Candid.Net/PatientAr/V1/V1Client.cs">ItemizeAsync</a>(claimId) -> WithRawResponseTask&lt;InvoiceItemizationResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Provides detailed itemization of invoice data for a specific claim.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.PatientAr.V1.ItemizeAsync("d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**claimId:** `string` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## PatientPayments V4
<details><summary><code>client.PatientPayments.V4.<a href="/src/Candid.Net/PatientPayments/V4/V4Client.cs">GetMultiAsync</a>(GetMultiPatientPaymentsRequest { ... }) -> WithRawResponseTask&lt;PatientPaymentsPage&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Returns all patient payments satisfying the search criteria AND whose organization_id matches
the current organization_id of the authenticated user.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.PatientPayments.V4.GetMultiAsync(new GetMultiPatientPaymentsRequest());
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `GetMultiPatientPaymentsRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.PatientPayments.V4.<a href="/src/Candid.Net/PatientPayments/V4/V4Client.cs">GetAsync</a>(patientPaymentId) -> WithRawResponseTask&lt;PatientPayment&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieves a previously created patient payment by its `patient_payment_id`.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.PatientPayments.V4.GetAsync("d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**patientPaymentId:** `string` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.PatientPayments.V4.<a href="/src/Candid.Net/PatientPayments/V4/V4Client.cs">CreateAsync</a>(PatientPaymentCreate { ... }) -> WithRawResponseTask&lt;PatientPayment&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Creates a new patient payment record and returns the newly created PatientPayment object.
The allocations can describe whether the payment is being applied toward a specific service line,
claim, or billing provider.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.PatientPayments.V4.CreateAsync(
    new PatientPaymentCreate
    {
        AmountCents = 1,
        PatientExternalId = "patient_external_id",
        Allocations = new List<AllocationCreate>()
        {
            new AllocationCreate
            {
                AmountCents = 1,
                Target = new AllocationTargetCreate(
                    new AllocationTargetCreate.ServiceLineById(
                        "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32"
                    )
                ),
            },
            new AllocationCreate
            {
                AmountCents = 1,
                Target = new AllocationTargetCreate(
                    new AllocationTargetCreate.ServiceLineById(
                        "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32"
                    )
                ),
            },
        },
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `PatientPaymentCreate` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.PatientPayments.V4.<a href="/src/Candid.Net/PatientPayments/V4/V4Client.cs">UpdateAsync</a>(patientPaymentId, PatientPaymentUpdate { ... }) -> WithRawResponseTask&lt;PatientPayment&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Updates the patient payment record matching the provided patient_payment_id.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.PatientPayments.V4.UpdateAsync(
    "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
    new PatientPaymentUpdate()
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**patientPaymentId:** `string` 
    
</dd>
</dl>

<dl>
<dd>

**request:** `PatientPaymentUpdate` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.PatientPayments.V4.<a href="/src/Candid.Net/PatientPayments/V4/V4Client.cs">DeleteAsync</a>(patientPaymentId) -> WithRawResponseTask</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Deletes the patient payment record matching the provided patient_payment_id.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.PatientPayments.V4.DeleteAsync("d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**patientPaymentId:** `string` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## PatientRefunds V1
<details><summary><code>client.PatientRefunds.V1.<a href="/src/Candid.Net/PatientRefunds/V1/V1Client.cs">GetMultiAsync</a>(GetMultiPatientRefundsRequest { ... }) -> WithRawResponseTask&lt;PatientRefundsPage&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Returns all patient refunds satisfying the search criteria AND whose organization_id matches
the current organization_id of the authenticated user.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.PatientRefunds.V1.GetMultiAsync(new GetMultiPatientRefundsRequest());
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `GetMultiPatientRefundsRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.PatientRefunds.V1.<a href="/src/Candid.Net/PatientRefunds/V1/V1Client.cs">GetAsync</a>(patientRefundId) -> WithRawResponseTask&lt;PatientRefund&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieves a previously created patient refund by its `patient_refund_id`.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.PatientRefunds.V1.GetAsync("d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**patientRefundId:** `string` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.PatientRefunds.V1.<a href="/src/Candid.Net/PatientRefunds/V1/V1Client.cs">CreateAsync</a>(PatientRefundCreate { ... }) -> WithRawResponseTask&lt;PatientRefund&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Creates a new patient refund record and returns the newly created PatientRefund object.
The allocations can describe whether the refund is being applied toward a specific service line,
claim, or billing provider.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.PatientRefunds.V1.CreateAsync(
    new PatientRefundCreate
    {
        AmountCents = 1,
        PatientExternalId = "patient_external_id",
        Allocations = new List<AllocationCreate>()
        {
            new AllocationCreate
            {
                AmountCents = 1,
                Target = new AllocationTargetCreate(
                    new AllocationTargetCreate.ServiceLineById(
                        "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32"
                    )
                ),
            },
            new AllocationCreate
            {
                AmountCents = 1,
                Target = new AllocationTargetCreate(
                    new AllocationTargetCreate.ServiceLineById(
                        "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32"
                    )
                ),
            },
        },
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `PatientRefundCreate` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.PatientRefunds.V1.<a href="/src/Candid.Net/PatientRefunds/V1/V1Client.cs">UpdateAsync</a>(patientRefundId, PatientRefundUpdate { ... }) -> WithRawResponseTask&lt;PatientRefund&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Updates the patient refund record matching the provided patient_refund_id.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.PatientRefunds.V1.UpdateAsync(
    "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
    new PatientRefundUpdate()
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**patientRefundId:** `string` 
    
</dd>
</dl>

<dl>
<dd>

**request:** `PatientRefundUpdate` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.PatientRefunds.V1.<a href="/src/Candid.Net/PatientRefunds/V1/V1Client.cs">DeleteAsync</a>(patientRefundId) -> WithRawResponseTask</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Deletes the patient refund record matching the provided patient_refund_id.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.PatientRefunds.V1.DeleteAsync("d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**patientRefundId:** `string` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## PayerGroups V1
<details><summary><code>client.PayerGroups.V1.<a href="/src/Candid.Net/PayerGroups/V1/V1Client.cs">GetMultiAsync</a>(PayerGroupGetMultiRequest { ... }) -> WithRawResponseTask&lt;PayerGroupPage&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Returns all payer groups matching filter criteria.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.PayerGroups.V1.GetMultiAsync(new PayerGroupGetMultiRequest());
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `PayerGroupGetMultiRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.PayerGroups.V1.<a href="/src/Candid.Net/PayerGroups/V1/V1Client.cs">GetAsync</a>(payerGroupId) -> WithRawResponseTask&lt;PayerGroup&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Return a payer group with a given ID.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.PayerGroups.V1.GetAsync("d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**payerGroupId:** `string` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.PayerGroups.V1.<a href="/src/Candid.Net/PayerGroups/V1/V1Client.cs">CreateAsync</a>(CreatePayerGroupRequest { ... }) -> WithRawResponseTask&lt;PayerGroup&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Create a payer group. When `payer_plan_group_ids` is provided, moves those plans into
the new group atomically (same transaction). On any failure the group is not created
and no plans are moved.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.PayerGroups.V1.CreateAsync(new CreatePayerGroupRequest { Name = "name" });
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `CreatePayerGroupRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.PayerGroups.V1.<a href="/src/Candid.Net/PayerGroups/V1/V1Client.cs">UpdateAsync</a>(payerGroupId, MutablePayerGroup { ... }) -> WithRawResponseTask&lt;PayerGroup&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Update the name of a payer group
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.PayerGroups.V1.UpdateAsync(
    "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
    new MutablePayerGroup { Name = "name" }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**payerGroupId:** `string` 
    
</dd>
</dl>

<dl>
<dd>

**request:** `MutablePayerGroup` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.PayerGroups.V1.<a href="/src/Candid.Net/PayerGroups/V1/V1Client.cs">CreatePayerPlanAsync</a>(payerGroupId, MutablePayerPlanGroup { ... }) -> WithRawResponseTask&lt;PayerPlanGroup&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Creates a payer plan directly in the given payer group. The payer plan is immediately covered by any
contracts, credentialing, and fee schedules attached to the payer group.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.PayerGroups.V1.CreatePayerPlanAsync(
    "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
    new MutablePayerPlanGroup
    {
        PlanGroupName = "plan_group_name",
        PayerUuid = "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
        PlanType = SourceOfPaymentCode.SelfPay,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**payerGroupId:** `string` 
    
</dd>
</dl>

<dl>
<dd>

**request:** `MutablePayerPlanGroup` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## PayerPlanGroups V1
<details><summary><code>client.PayerPlanGroups.V1.<a href="/src/Candid.Net/PayerPlanGroups/V1/V1Client.cs">GetMultiAsync</a>(PayerPlanGroupGetMultiRequest { ... }) -> WithRawResponseTask&lt;PayerPlanGroupPage&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Returns all payer plans matching filter criteria.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.PayerPlanGroups.V1.GetMultiAsync(new PayerPlanGroupGetMultiRequest());
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `PayerPlanGroupGetMultiRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.PayerPlanGroups.V1.<a href="/src/Candid.Net/PayerPlanGroups/V1/V1Client.cs">GetAsync</a>(payerPlanGroupId) -> WithRawResponseTask&lt;PayerPlanGroup&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Return a payer plan with a given ID.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.PayerPlanGroups.V1.GetAsync("d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**payerPlanGroupId:** `string` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.PayerPlanGroups.V1.<a href="/src/Candid.Net/PayerPlanGroups/V1/V1Client.cs">CreateAsync</a>(MutablePayerPlanGroup { ... }) -> WithRawResponseTask&lt;PayerPlanGroup&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Create a payer plan.

Note: If your org does not have access to Payer Plans, you cannot use APIs to create Payer Plans.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.PayerPlanGroups.V1.CreateAsync(
    new MutablePayerPlanGroup
    {
        PlanGroupName = "plan_group_name",
        PayerUuid = "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
        PlanType = SourceOfPaymentCode.SelfPay,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `MutablePayerPlanGroup` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.PayerPlanGroups.V1.<a href="/src/Candid.Net/PayerPlanGroups/V1/V1Client.cs">UpdateAsync</a>(payerPlanGroupId, MutablePayerPlanGroup { ... }) -> WithRawResponseTask&lt;PayerPlanGroup&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Update any of the fields on a payer plan.

Note: If your org does not have access to Payer Plans, you cannot use APIs to update Payer Plans.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.PayerPlanGroups.V1.UpdateAsync(
    "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
    new MutablePayerPlanGroup
    {
        PlanGroupName = "plan_group_name",
        PayerUuid = "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
        PlanType = SourceOfPaymentCode.SelfPay,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**payerPlanGroupId:** `string` 
    
</dd>
</dl>

<dl>
<dd>

**request:** `MutablePayerPlanGroup` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.PayerPlanGroups.V1.<a href="/src/Candid.Net/PayerPlanGroups/V1/V1Client.cs">DeactivateAsync</a>(payerPlanGroupId) -> WithRawResponseTask&lt;PayerPlanGroup&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Marks the payer plan as deactivated.

Note: If your org does not have access to Payer Plans, you cannot use APIs to deactivate Payer Plans.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.PayerPlanGroups.V1.DeactivateAsync("d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**payerPlanGroupId:** `string` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Payers V3
<details><summary><code>client.Payers.V3.<a href="/src/Candid.Net/Payers/V3/V3Client.cs">GetAsync</a>(payerUuid) -> WithRawResponseTask&lt;Payer&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Payers.V3.GetAsync("d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**payerUuid:** `string` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Payers.V3.<a href="/src/Candid.Net/Payers/V3/V3Client.cs">GetAllAsync</a>(GetAllPayersRequest { ... }) -> WithRawResponseTask&lt;PayerPage&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Payers.V3.GetAllAsync(
    new global::Candid.Net.Payers.V3.GetAllPayersRequest
    {
        Limit = 100,
        SearchTerm = "john",
        PageToken = "eyJ0b2tlbiI6IjEiLCJwYWdlX3Rva2VuIjoiMiJ9",
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `GetAllPayersRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Payers V4
<details><summary><code>client.Payers.V4.<a href="/src/Candid.Net/Payers/V4/V4Client.cs">GetAsync</a>(payerUuid) -> WithRawResponseTask&lt;Payer&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Payers.V4.GetAsync("d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**payerUuid:** `string` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Payers.V4.<a href="/src/Candid.Net/Payers/V4/V4Client.cs">GetAllAsync</a>(GetAllPayersRequest { ... }) -> WithRawResponseTask&lt;PayerPage&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Payers.V4.GetAllAsync(new global::Candid.Net.Payers.V4.GetAllPayersRequest());
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `GetAllPayersRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## PreServiceRules V1
<details><summary><code>client.PreServiceRules.V1.<a href="/src/Candid.Net/PreServiceRules/V1/V1Client.cs">CreateEncounterRunAsync</a>(PreServiceEncounterRunCreate { ... }) -> WithRawResponseTask&lt;string&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Submit a representation of an encounter to the Candid rules engine. Note that this encounter will not be created in Candid.
Returns a run_id that can be polled via GET /runs/{run_id} to retrieve the results once complete.

Retries:
- 503 Service Unavailable is temporary. Retry with exponential backoff and jitter, wait at least the number of seconds in the Retry-After header, and send the same idempotency_key so the retry is deduplicated. Stop after 5 attempts.
- 422 Unprocessable Entity means the request is invalid. Resending it unchanged returns the same error; fix the request first.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.PreServiceRules.V1.CreateEncounterRunAsync(
    new PreServiceEncounterRunCreate
    {
        Entity = new PreServiceEncounterCreate
        {
            ExternalId = "enc-123",
            PatientAuthorizedRelease = true,
            BenefitsAssignedToProvider = true,
            ProviderAcceptsAssignment = true,
            ResponsibleParty = ResponsiblePartyType.InsurancePay,
            SubmissionExpectation = EncounterSubmissionExpectation.TargetProfessional,
            DateOfService = new DateOnly(2026, 10, 15),
            Patient = new PatientCreate
            {
                ExternalId = "p-456",
                FirstName = "Jane",
                LastName = "Doe",
                Gender = global::Candid.Net.Individual.Gender.Female,
                DateOfBirth = new DateOnly(1960, 1, 1),
                Address = new StreetAddressShortZip
                {
                    Address1 = "1 Main St",
                    City = "Fairfax",
                    State = State.Va,
                    ZipCode = "22031",
                },
            },
            RenderingProvider = new RenderingProvider
            {
                FirstName = "Ada",
                LastName = "Lovelace",
                Npi = "1234567893",
            },
            BillingProvider = new BillingProvider
            {
                Npi = "1558375857",
                TaxId = "202265068",
                OrganizationName = "Example Clinic",
                Address = new StreetAddressLongZip
                {
                    Address1 = "1 Main St",
                    City = "Fairfax",
                    State = State.Va,
                    ZipCode = "22031",
                    ZipPlusFourCode = "4634",
                },
            },
            SubscriberPrimary = new SubscriberCreate
            {
                FirstName = "Jane",
                LastName = "Doe",
                Gender = global::Candid.Net.Individual.Gender.Female,
                PatientRelationshipToSubscriberCode = PatientRelationshipToInsuredCodeAll.Self,
                InsuranceCard = new InsuranceCardCreate
                {
                    MemberId = "123456789",
                    PayerName = "Example Payer",
                    PayerId = "12345",
                },
            },
            HealthCareCodeInformation = new HealthCareCodeInformationCreate
            {
                PrincipalDiagnosis = new PrincipalDiagnosisNew
                {
                    PrimaryDiagnosisCode = "Z01.411",
                    PrincipalDiagnosisCodeQualifier = PrincipalDiagnosisCodeQualifier.Cabk,
                },
            },
            ServiceLines = new List<UniversalServiceLineCreate>()
            {
                new UniversalServiceLineCreate
                {
                    ProcedureCode = "99213",
                    Quantity = "1",
                    Units = ServiceLineUnits.Un,
                    ChargeAmountCents = 20600,
                    DiagnosisPointers = new List<int>() { 0 },
                },
            },
        },
        PipelineId = "pre-service-claim-athena",
        EnabledRuleIds = new List<string>() { },
        DisabledRuleIds = new List<string>() { },
        IdempotencyKey = "enc-123-run-1",
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `PreServiceEncounterRunCreate` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.PreServiceRules.V1.<a href="/src/Candid.Net/PreServiceRules/V1/V1Client.cs">GetRunAsync</a>(runId, GetPreServiceRunRequest { ... }) -> WithRawResponseTask&lt;PreServiceRun&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve the result of a pre-service run. This endpoint supports long-polling.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.PreServiceRules.V1.GetRunAsync(
    "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
    new GetPreServiceRunRequest()
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**runId:** `string` 
    
</dd>
</dl>

<dl>
<dd>

**request:** `GetPreServiceRunRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.PreServiceRules.V1.<a href="/src/Candid.Net/PreServiceRules/V1/V1Client.cs">GetPipelinesAsync</a>() -> WithRawResponseTask&lt;IEnumerable&lt;PreServicePipelineSummary&gt;&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

List the pre-service pipelines available to the authenticated organization.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.PreServiceRules.V1.GetPipelinesAsync();
```
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## ServiceLines V2
<details><summary><code>client.ServiceLines.V2.<a href="/src/Candid.Net/ServiceLines/V2/V2Client.cs">CreateAsync</a>(ServiceLineCreateStandalone { ... }) -> WithRawResponseTask&lt;ServiceLine&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.ServiceLines.V2.CreateAsync(
    new ServiceLineCreateStandalone
    {
        ProcedureCode = "procedure_code",
        Quantity = "quantity",
        Units = ServiceLineUnits.Mj,
        ClaimId = "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `ServiceLineCreateStandalone` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.ServiceLines.V2.<a href="/src/Candid.Net/ServiceLines/V2/V2Client.cs">CreateUniversalAsync</a>(UniversalServiceLineCreateStandalone { ... }) -> WithRawResponseTask&lt;ServiceLine&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.ServiceLines.V2.CreateUniversalAsync(
    new UniversalServiceLineCreateStandalone
    {
        Quantity = "quantity",
        Units = ServiceLineUnits.Mj,
        ClaimId = "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `UniversalServiceLineCreateStandalone` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.ServiceLines.V2.<a href="/src/Candid.Net/ServiceLines/V2/V2Client.cs">UpdateUniversalAsync</a>(serviceLineId, UniversalServiceLineUpdate { ... }) -> WithRawResponseTask&lt;ServiceLine&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.ServiceLines.V2.UpdateUniversalAsync(
    "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
    new UniversalServiceLineUpdate()
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**serviceLineId:** `string` 
    
</dd>
</dl>

<dl>
<dd>

**request:** `UniversalServiceLineUpdate` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.ServiceLines.V2.<a href="/src/Candid.Net/ServiceLines/V2/V2Client.cs">UpdateAsync</a>(serviceLineId, ServiceLineUpdate { ... }) -> WithRawResponseTask&lt;ServiceLine&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.ServiceLines.V2.UpdateAsync(
    "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
    new ServiceLineUpdate()
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**serviceLineId:** `string` 
    
</dd>
</dl>

<dl>
<dd>

**request:** `ServiceLineUpdate` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.ServiceLines.V2.<a href="/src/Candid.Net/ServiceLines/V2/V2Client.cs">DeleteAsync</a>(serviceLineId) -> WithRawResponseTask</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.ServiceLines.V2.DeleteAsync("d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**serviceLineId:** `string` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.ServiceLines.V2.<a href="/src/Candid.Net/ServiceLines/V2/V2Client.cs">UpsertByExternalIdAsync</a>(externalId, ServiceLineCreateStandalone { ... }) -> WithRawResponseTask&lt;ServiceLine&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Creates or updates a service line based on the combination of external_id and claim_id.

- If a service line with the given external_id and claim_id already exists for the organization, it will be updated.
- If no service line exists with that combination, a new service line will be created with the provided external_id.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.ServiceLines.V2.UpsertByExternalIdAsync(
    "external_id",
    new ServiceLineCreateStandalone
    {
        ProcedureCode = "procedure_code",
        Quantity = "quantity",
        Units = ServiceLineUnits.Mj,
        ClaimId = "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**externalId:** `string` — The external_id of the service line to create or update.
    
</dd>
</dl>

<dl>
<dd>

**request:** `ServiceLineCreateStandalone` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Superbills V1
<details><summary><code>client.Superbills.V1.<a href="/src/Candid.Net/Superbills/V1/V1Client.cs">CreateSuperbillAsync</a>(CreateSuperbillRequest { ... }) -> WithRawResponseTask&lt;SuperbillResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Superbills.V1.CreateSuperbillAsync(
    new CreateSuperbillRequest
    {
        PatientExternalId = "patient_external_id",
        DateRangeMin = new DateOnly(2023, 1, 15),
        DateRangeMax = new DateOnly(2023, 1, 15),
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `CreateSuperbillRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Tasks V3
<details><summary><code>client.Tasks.V3.<a href="/src/Candid.Net/Tasks/V3/V3Client.cs">GetActionsAsync</a>(taskId) -> WithRawResponseTask&lt;TaskActions&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Tasks.V3.GetActionsAsync("d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**taskId:** `string` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Tasks.V3.<a href="/src/Candid.Net/Tasks/V3/V3Client.cs">GetMultiAsync</a>(GetAllTasksRequest { ... }) -> WithRawResponseTask&lt;TaskPage&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Tasks.V3.GetMultiAsync(new GetAllTasksRequest());
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `GetAllTasksRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Tasks.V3.<a href="/src/Candid.Net/Tasks/V3/V3Client.cs">GetAsync</a>(taskId) -> WithRawResponseTask&lt;Task&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Tasks.V3.GetAsync("d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**taskId:** `string` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Tasks.V3.<a href="/src/Candid.Net/Tasks/V3/V3Client.cs">CreateAsync</a>(TaskCreateV3 { ... }) -> WithRawResponseTask&lt;Task&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Tasks.V3.CreateAsync(
    new TaskCreateV3
    {
        EncounterId = "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
        TaskType = TaskType.CustomerDataRequest,
        Description = "description",
        WorkQueueId = "work_queue_id",
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `TaskCreateV3` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Tasks.V3.<a href="/src/Candid.Net/Tasks/V3/V3Client.cs">UpdateAsync</a>(taskId, TaskUpdateV3 { ... }) -> WithRawResponseTask&lt;Task&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Tasks.V3.UpdateAsync("d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32", new TaskUpdateV3());
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**taskId:** `string` 
    
</dd>
</dl>

<dl>
<dd>

**request:** `TaskUpdateV3` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Users V2
<details><summary><code>client.Users.V2.<a href="/src/Candid.Net/Users/V2/V2Client.cs">CreateM2MUserV2Async</a>(M2MUserCreateV2 { ... }) -> WithRawResponseTask&lt;M2MUserResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Provisions a machine-to-machine (M2M) API user. Requires `organization_id`.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Users.V2.CreateM2MUserV2Async(
    new M2MUserCreateV2 { Name = "name", OrganizationId = "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32" }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `M2MUserCreateV2` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Views Dynamic V1
<details><summary><code>client.Views.Dynamic.V1.<a href="/src/Candid.Net/Views/Dynamic/V1/V1Client.cs">ResolveAsync</a>(claimDynamicViewId, ResolveDynamicView { ... }) -> WithRawResponseTask&lt;EncounterSummaryPage&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Resolves a dynamic view to the EncounterSummaries currently present in this view.
Body parameters can include sorting controls.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Views.Dynamic.V1.ResolveAsync(
    "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
    new ResolveDynamicView()
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**claimDynamicViewId:** `string` 
    
</dd>
</dl>

<dl>
<dd>

**request:** `ResolveDynamicView` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## WriteOffs V1
<details><summary><code>client.WriteOffs.V1.<a href="/src/Candid.Net/WriteOffs/V1/V1Client.cs">GetMultiAsync</a>(GetMultiWriteOffsRequest { ... }) -> WithRawResponseTask&lt;WriteOffsPage&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Returns all write-offs satisfying the search criteria.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.WriteOffs.V1.GetMultiAsync(new GetMultiWriteOffsRequest());
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `GetMultiWriteOffsRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.WriteOffs.V1.<a href="/src/Candid.Net/WriteOffs/V1/V1Client.cs">GetAsync</a>(writeOffId) -> WithRawResponseTask&lt;WriteOff&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieves a previously created write off by its `write_off_id`.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.WriteOffs.V1.GetAsync("d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**writeOffId:** `string` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.WriteOffs.V1.<a href="/src/Candid.Net/WriteOffs/V1/V1Client.cs">CreateAsync</a>(CreateWriteOffsRequest { ... }) -> WithRawResponseTask&lt;CreateWriteOffsResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Creates one or many write-offs applied toward a specific service line,
claim, or billing provider.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.WriteOffs.V1.CreateAsync(
    new CreateWriteOffsRequest
    {
        WriteOffs = new List<WriteOffCreate>()
        {
            new WriteOffCreate(
                new global::Candid.Net.WriteOffs.V1.WriteOffCreate.Patient(
                    new PatientWriteOffCreate
                    {
                        WriteOffTimestamp = new DateTime(2024, 01, 15, 09, 30, 00, 000),
                        WriteOffReason = PatientWriteOffReason.SmallBalance,
                        ServiceLineId = "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
                        AmountCents = 1,
                    }
                )
            ),
            new WriteOffCreate(
                new global::Candid.Net.WriteOffs.V1.WriteOffCreate.Patient(
                    new PatientWriteOffCreate
                    {
                        WriteOffTimestamp = new DateTime(2024, 01, 15, 09, 30, 00, 000),
                        WriteOffReason = PatientWriteOffReason.SmallBalance,
                        ServiceLineId = "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
                        AmountCents = 1,
                    }
                )
            ),
        },
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `CreateWriteOffsRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.WriteOffs.V1.<a href="/src/Candid.Net/WriteOffs/V1/V1Client.cs">RevertAsync</a>(writeOffId) -> WithRawResponseTask&lt;WriteOff&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Reverts a write off given a `write_off_id`.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.WriteOffs.V1.RevertAsync("d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**writeOffId:** `string` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.WriteOffs.V1.<a href="/src/Candid.Net/WriteOffs/V1/V1Client.cs">RevertInsuranceBalanceAdjustmentAsync</a>(adjustmentId) -> WithRawResponseTask&lt;WriteOff&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Reverts an Insurance Balance Adjustment given an `adjustment_id`
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.WriteOffs.V1.RevertInsuranceBalanceAdjustmentAsync(
    "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32"
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**adjustmentId:** `string` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.WriteOffs.V1.<a href="/src/Candid.Net/WriteOffs/V1/V1Client.cs">RevertEraOriginatedInsuranceBalanceAdjustmentAsync</a>(adjustmentId) -> WithRawResponseTask&lt;string&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Reverts an ERA-originated Insurance Balance Adjustment given an `adjustment_id`
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.WriteOffs.V1.RevertEraOriginatedInsuranceBalanceAdjustmentAsync(
    "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32"
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**adjustmentId:** `string` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## PreEncounter Appointments V1
<details><summary><code>client.PreEncounter.Appointments.V1.<a href="/src/Candid.Net/PreEncounter/Appointments/V1/V1Client.cs">CreateAsync</a>(MutableAppointment { ... }) -> WithRawResponseTask&lt;Appointment&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Adds an appointment.  VersionConflictError is returned when the placer_appointment_id is already in use.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.PreEncounter.Appointments.V1.CreateAsync(
    new MutableAppointment
    {
        PatientId = "patient_id",
        StartTimestamp = new DateTime(2024, 01, 15, 09, 30, 00, 000),
        ServiceDuration = 1,
        Services = new List<Service>() { new Service(), new Service() },
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `MutableAppointment` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.PreEncounter.Appointments.V1.<a href="/src/Candid.Net/PreEncounter/Appointments/V1/V1Client.cs">GetVisitsAsync</a>(VisitsRequest { ... }) -> WithRawResponseTask&lt;VisitsPage&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Gets all Visits within a given time range. The return list is ordered by start_time ascending.

**IMPORTANT:** This endpoint requires a date filter on `appointment.startTimestamp` to ensure acceptable query performance.
Without date filtering, the query can take 50+ seconds on large datasets due to grouping and aggregation operations.

Example filters:
- `appointment.startTimestamp|gt|2024-01-01` - appointments after January 1, 2024
- `appointment.startTimestamp|eq|2024-12-08` - appointments on December 8, 2024
- `appointment.startTimestamp|lt|2024-12-31` - appointments before December 31, 2024

You can combine the date filter with other filters using commas:
- `appointment.startTimestamp|gt|2024-01-01,appointment.status|eq|PENDING`
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.PreEncounter.Appointments.V1.GetVisitsAsync(new VisitsRequest());
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `VisitsRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.PreEncounter.Appointments.V1.<a href="/src/Candid.Net/PreEncounter/Appointments/V1/V1Client.cs">GetCountsAsync</a>(CountsRequest { ... }) -> WithRawResponseTask&lt;CountsResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Gets aggregate counts for the visits matching the given filters.

The counts respect all provided filters but are independent of pagination, so this can be fetched
once when filters change instead of on every page of `get_visits`.

**IMPORTANT:** Like `get_visits`, this endpoint requires a date filter on `appointment.startTimestamp`
to ensure acceptable query performance.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.PreEncounter.Appointments.V1.GetCountsAsync(new CountsRequest());
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `CountsRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.PreEncounter.Appointments.V1.<a href="/src/Candid.Net/PreEncounter/Appointments/V1/V1Client.cs">GetAsync</a>(id) -> WithRawResponseTask&lt;Appointment&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Gets an appointment.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.PreEncounter.Appointments.V1.GetAsync("id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.PreEncounter.Appointments.V1.<a href="/src/Candid.Net/PreEncounter/Appointments/V1/V1Client.cs">GetHistoryAsync</a>(id) -> WithRawResponseTask&lt;IEnumerable&lt;Appointment&gt;&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Gets an appointment along with it's full history.  The return list is ordered by version ascending.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.PreEncounter.Appointments.V1.GetHistoryAsync("id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.PreEncounter.Appointments.V1.<a href="/src/Candid.Net/PreEncounter/Appointments/V1/V1Client.cs">UpdateAsync</a>(id, version, MutableAppointment { ... }) -> WithRawResponseTask&lt;Appointment&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Updates an appointment. The path must contain the next version number to prevent race conditions. For example, if the current version of the appointment is n, you will need to send a request to this endpoint with `/{id}/n+1` to update the appointment. Updating historic versions is not supported.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.PreEncounter.Appointments.V1.UpdateAsync(
    "id",
    "version",
    new MutableAppointment
    {
        PatientId = "patient_id",
        StartTimestamp = new DateTime(2024, 01, 15, 09, 30, 00, 000),
        ServiceDuration = 1,
        Services = new List<Service>() { new Service(), new Service() },
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` 
    
</dd>
</dl>

<dl>
<dd>

**version:** `string` 
    
</dd>
</dl>

<dl>
<dd>

**request:** `MutableAppointment` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.PreEncounter.Appointments.V1.<a href="/src/Candid.Net/PreEncounter/Appointments/V1/V1Client.cs">ScanAsync</a>(AppointmentScanRequest { ... }) -> WithRawResponseTask&lt;IEnumerable&lt;Appointment&gt;&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Scans up to 100 appointment updates.  The since query parameter is inclusive, and the result list is ordered by updatedAt ascending.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.PreEncounter.Appointments.V1.ScanAsync(
    new AppointmentScanRequest { Since = new DateTime(2024, 01, 15, 09, 30, 00, 000) }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `AppointmentScanRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.PreEncounter.Appointments.V1.<a href="/src/Candid.Net/PreEncounter/Appointments/V1/V1Client.cs">DeactivateAsync</a>(id, version, AppointmentDeactivateRequest { ... }) -> WithRawResponseTask</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Sets an appointment as deactivated.  The path must contain the most recent version to prevent race conditions.  Deactivating historic versions is not supported. Subsequent updates via PUT to the appointment will "reactivate" the appointment, set the deactivated flag to false, and clear the cancellation reason.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.PreEncounter.Appointments.V1.DeactivateAsync(
    "id",
    "version",
    new AppointmentDeactivateRequest()
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` 
    
</dd>
</dl>

<dl>
<dd>

**version:** `string` 
    
</dd>
</dl>

<dl>
<dd>

**request:** `AppointmentDeactivateRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## PreEncounter Coverages V1
<details><summary><code>client.PreEncounter.Coverages.V1.<a href="/src/Candid.Net/PreEncounter/Coverages/V1/V1Client.cs">CreateAsync</a>(MutableCoverage { ... }) -> WithRawResponseTask&lt;Coverage&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Creates a new Coverage. A Coverage provides the high-level identifiers and descriptors of a specific insurance plan for a specific individual - typically the information you can find on an insurance card. Additionally a coverage will include detailed benefits information covered by the specific plan for the individual.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.PreEncounter.Coverages.V1.CreateAsync(
    new MutableCoverage
    {
        Status = CoverageStatus.Active,
        Subscriber = new global::Candid.Net.PreEncounter.Coverages.V1.Subscriber
        {
            Name = new HumanName
            {
                Family = "family",
                Given = new List<string>() { "given", "given" },
                Use = NameUse.Usual,
            },
            BiologicalSex = Sex.Female,
        },
        Relationship = Relationship.Self,
        Patient = "patient",
        InsurancePlan = new InsurancePlan
        {
            MemberId = "member_id",
            PayerId = "payer_id",
            PayerName = "payer_name",
        },
        Verified = true,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `MutableCoverage` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.PreEncounter.Coverages.V1.<a href="/src/Candid.Net/PreEncounter/Coverages/V1/V1Client.cs">UpdateAsync</a>(id, version, MutableCoverage { ... }) -> WithRawResponseTask&lt;Coverage&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Updates a Coverage. The path must contain the next version number to prevent race conditions. For example, if the current version of the coverage is n, you will need to send a request to this endpoint with `/{id}/n+1` to update the coverage. Updating historic versions is not supported.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.PreEncounter.Coverages.V1.UpdateAsync(
    "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
    "version",
    new MutableCoverage
    {
        Status = CoverageStatus.Active,
        Subscriber = new global::Candid.Net.PreEncounter.Coverages.V1.Subscriber
        {
            Name = new HumanName
            {
                Family = "family",
                Given = new List<string>() { "given", "given" },
                Use = NameUse.Usual,
            },
            BiologicalSex = Sex.Female,
        },
        Relationship = Relationship.Self,
        Patient = "patient",
        InsurancePlan = new InsurancePlan
        {
            MemberId = "member_id",
            PayerId = "payer_id",
            PayerName = "payer_name",
        },
        Verified = true,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` 
    
</dd>
</dl>

<dl>
<dd>

**version:** `string` 
    
</dd>
</dl>

<dl>
<dd>

**request:** `MutableCoverage` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.PreEncounter.Coverages.V1.<a href="/src/Candid.Net/PreEncounter/Coverages/V1/V1Client.cs">GetMultiPaginatedAsync</a>(CoverageGetMultiPaginatedRequest { ... }) -> WithRawResponseTask&lt;CoveragesPage&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Returns a page of Coverages based on the search criteria.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.PreEncounter.Coverages.V1.GetMultiPaginatedAsync(
    new CoverageGetMultiPaginatedRequest()
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `CoverageGetMultiPaginatedRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.PreEncounter.Coverages.V1.<a href="/src/Candid.Net/PreEncounter/Coverages/V1/V1Client.cs">GetAsync</a>(id) -> WithRawResponseTask&lt;Coverage&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

gets a specific Coverage
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.PreEncounter.Coverages.V1.GetAsync("d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.PreEncounter.Coverages.V1.<a href="/src/Candid.Net/PreEncounter/Coverages/V1/V1Client.cs">GetHistoryAsync</a>(id, CoveragesGetHistoryRequest { ... }) -> WithRawResponseTask&lt;IEnumerable&lt;Coverage&gt;&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Gets a coverage's history. Full history is returned if no filters are 
defined. The return list is ordered by version, defaulting to ascending.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.PreEncounter.Coverages.V1.GetHistoryAsync(
    "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
    new CoveragesGetHistoryRequest()
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` 
    
</dd>
</dl>

<dl>
<dd>

**request:** `CoveragesGetHistoryRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.PreEncounter.Coverages.V1.<a href="/src/Candid.Net/PreEncounter/Coverages/V1/V1Client.cs">GetMultiAsync</a>(CoverageGetMultiRequest { ... }) -> WithRawResponseTask&lt;IEnumerable&lt;Coverage&gt;&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Returns a list of Coverages based on the search criteria.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.PreEncounter.Coverages.V1.GetMultiAsync(new CoverageGetMultiRequest());
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `CoverageGetMultiRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.PreEncounter.Coverages.V1.<a href="/src/Candid.Net/PreEncounter/Coverages/V1/V1Client.cs">ScanAsync</a>(CoverageScanRequest { ... }) -> WithRawResponseTask&lt;IEnumerable&lt;Coverage&gt;&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Scans up to 100 coverage updates. The since query parameter is inclusive, and the result list is ordered by updatedAt ascending.

**Polling Pattern:**
To continuously poll for updates without gaps:
1. Make your initial request with a `since` timestamp (e.g., `since=2020-01-01T13:00:00.000Z`)
2. The API returns up to 100 coverage records, sorted by `updated_at` ascending
3. Find the `updated_at` value from the last record in the response
4. Use that `updated_at` value as the `since` parameter in your next request
5. Repeat steps 2-4 to ingest updates until you receive an empty list

**Important Notes:**
- The `since` parameter is inclusive, so you may receive the last record from the previous batch again (you can deduplicate by ID and version)
- All coverage records include `updated_at`, `id`, `version`, `deactivated`, and `updating_user` fields for tracking changes
- Timestamps have millisecond resolution for precise ordering
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.PreEncounter.Coverages.V1.ScanAsync(
    new CoverageScanRequest { Since = new DateTime(2024, 01, 15, 09, 30, 00, 000) }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `CoverageScanRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.PreEncounter.Coverages.V1.<a href="/src/Candid.Net/PreEncounter/Coverages/V1/V1Client.cs">BatchUpdatePpgAsync</a>(ppgId, PayerPlanGroupFields { ... }) -> WithRawResponseTask</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Finds all coverages associated with the given ppg_id and updates the ppg_fields for each coverage.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.PreEncounter.Coverages.V1.BatchUpdatePpgAsync(
    "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
    new PayerPlanGroupFields
    {
        PayerPlanGroupId = "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
        PayerId = "payer_id",
        PayerName = "payer_name",
        PlanType = global::Candid.Net.PreEncounter.Coverages.V1.NetworkType.SelfPay,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**ppgId:** `string` 
    
</dd>
</dl>

<dl>
<dd>

**request:** `PayerPlanGroupFields` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.PreEncounter.Coverages.V1.<a href="/src/Candid.Net/PreEncounter/Coverages/V1/V1Client.cs">CheckEligibilityAsync</a>(id, CheckEligibilityRequest { ... }) -> WithRawResponseTask&lt;EligibilityCheckMetadata&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Initiates an eligibility check. Returns the metadata of the check if successfully initiated.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.PreEncounter.Coverages.V1.CheckEligibilityAsync(
    "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
    new CheckEligibilityRequest
    {
        ServiceCode = ServiceTypeCode.MedicalCare,
        DateOfService = new DateOnly(2023, 1, 15),
        Npi = "npi",
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` 
    
</dd>
</dl>

<dl>
<dd>

**request:** `CheckEligibilityRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.PreEncounter.Coverages.V1.<a href="/src/Candid.Net/PreEncounter/Coverages/V1/V1Client.cs">GetEligibilityAsync</a>(id, checkId) -> WithRawResponseTask&lt;CoverageEligibilityCheckResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Gets the eligibility of a patient for a specific coverage if successful.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.PreEncounter.Coverages.V1.GetEligibilityAsync(
    "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
    "check_id"
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` 
    
</dd>
</dl>

<dl>
<dd>

**checkId:** `string` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.PreEncounter.Coverages.V1.<a href="/src/Candid.Net/PreEncounter/Coverages/V1/V1Client.cs">CheckInsuranceDiscoveryAsync</a>(CheckInsuranceDiscoveryRequest { ... }) -> WithRawResponseTask&lt;InsuranceDiscoveryCheckMetadata&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Initiates an insurance discovery check via patientId. Returns the metadata of the check if successfully initiated.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.PreEncounter.Coverages.V1.CheckInsuranceDiscoveryAsync(
    new CheckInsuranceDiscoveryRequest
    {
        PatientId = "patient_id",
        DateOfService = new DateOnly(2023, 1, 15),
        Npi = "npi",
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `CheckInsuranceDiscoveryRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.PreEncounter.Coverages.V1.<a href="/src/Candid.Net/PreEncounter/Coverages/V1/V1Client.cs">CheckInsuranceDiscoveryPassthroughAsync</a>(InsuranceDiscoveryRequest { ... }) -> WithRawResponseTask&lt;InsuranceDiscoveryCheckMetadata&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Initiates an insurance discovery check. Returns the metadata of the check if successfully initiated. We recommend using this API over the eligibilityChecks insurance-discovery API, as it allows long-running discovery requests to complete.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.PreEncounter.Coverages.V1.CheckInsuranceDiscoveryPassthroughAsync(
    new InsuranceDiscoveryRequest
    {
        Provider = new InsuranceDiscoveryProvider { Npi = "npi" },
        Subscriber = new InsuranceDiscoverySubscriber
        {
            FirstName = "first_name",
            LastName = "last_name",
        },
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `InsuranceDiscoveryRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.PreEncounter.Coverages.V1.<a href="/src/Candid.Net/PreEncounter/Coverages/V1/V1Client.cs">GetInsuranceDiscoveryCheckMetadataAsync</a>(GetInsuranceDiscoveryCheckMetadataRequest { ... }) -> WithRawResponseTask&lt;IEnumerable&lt;InsuranceDiscoveryCheckMetadata&gt;&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Returns insurance discovery check metadata, filterable by patient.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.PreEncounter.Coverages.V1.GetInsuranceDiscoveryCheckMetadataAsync(
    new GetInsuranceDiscoveryCheckMetadataRequest { PatientId = "patient_id" }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `GetInsuranceDiscoveryCheckMetadataRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.PreEncounter.Coverages.V1.<a href="/src/Candid.Net/PreEncounter/Coverages/V1/V1Client.cs">GetInsuranceDiscoveryAsync</a>(checkId) -> WithRawResponseTask&lt;AsyncInsuranceDiscoveryCheckResult&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Gets the insurance discovery of a check id if successful.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.PreEncounter.Coverages.V1.GetInsuranceDiscoveryAsync("check_id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**checkId:** `string` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## PreEncounter EligibilityChecks V1
<details><summary><code>client.PreEncounter.EligibilityChecks.V1.<a href="/src/Candid.Net/PreEncounter/EligibilityChecks/V1/V1Client.cs">PostAsync</a>(EligibilityRequest { ... }) -> WithRawResponseTask&lt;EligibilityCheck&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Sends real-time eligibility checks to payers through Stedi.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.PreEncounter.EligibilityChecks.V1.PostAsync(
    new global::Candid.Net.PreEncounter.EligibilityChecks.V1.EligibilityRequest
    {
        PayerId = "payer_id",
        Provider = new IndividualProvider { Npi = "npi" },
        Subscriber = new MemberInfo { FirstName = "first_name", LastName = "last_name" },
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `EligibilityRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.PreEncounter.EligibilityChecks.V1.<a href="/src/Candid.Net/PreEncounter/EligibilityChecks/V1/V1Client.cs">BatchAsync</a>(IEnumerable&lt;EligibilityRequest&gt; { ... }) -> WithRawResponseTask&lt;BatchEligibilityResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Sends a batch of eligibility checks to payers through Stedi.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.PreEncounter.EligibilityChecks.V1.BatchAsync(
    new List<global::Candid.Net.PreEncounter.EligibilityChecks.V1.EligibilityRequest>()
    {
        new global::Candid.Net.PreEncounter.EligibilityChecks.V1.EligibilityRequest
        {
            PayerId = "payer_id",
            Provider = new IndividualProvider { Npi = "npi" },
            Subscriber = new MemberInfo { FirstName = "first_name", LastName = "last_name" },
        },
        new global::Candid.Net.PreEncounter.EligibilityChecks.V1.EligibilityRequest
        {
            PayerId = "payer_id",
            Provider = new IndividualProvider { Npi = "npi" },
            Subscriber = new MemberInfo { FirstName = "first_name", LastName = "last_name" },
        },
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `IEnumerable<EligibilityRequest>` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.PreEncounter.EligibilityChecks.V1.<a href="/src/Candid.Net/PreEncounter/EligibilityChecks/V1/V1Client.cs">PollBatchAsync</a>(batchId, BatchEligibilityPollRequest { ... }) -> WithRawResponseTask&lt;EligibilityCheckPage&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Polls the status of a batch eligibility check.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.PreEncounter.EligibilityChecks.V1.PollBatchAsync(
    "batch_id",
    new BatchEligibilityPollRequest()
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**batchId:** `string` 
    
</dd>
</dl>

<dl>
<dd>

**request:** `BatchEligibilityPollRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.PreEncounter.EligibilityChecks.V1.<a href="/src/Candid.Net/PreEncounter/EligibilityChecks/V1/V1Client.cs">PayerSearchAsync</a>(PayerSearchRequest { ... }) -> WithRawResponseTask&lt;PayerSearchResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Searches for payers that match the query parameters.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.PreEncounter.EligibilityChecks.V1.PayerSearchAsync(new PayerSearchRequest());
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `PayerSearchRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.PreEncounter.EligibilityChecks.V1.<a href="/src/Candid.Net/PreEncounter/EligibilityChecks/V1/V1Client.cs">RecommendationAsync</a>(EligibilityRecommendationRequest { ... }) -> WithRawResponseTask&lt;IEnumerable&lt;EligibilityRecommendation&gt;&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Gets recommendation for eligibility checks based on filters. This endpoint will retrieve all the latest eligibility recommendations for each 
eligibility recommendation type for the given filters. If you want to get a specific recommendation type, you can use the `type` query parameter.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.PreEncounter.EligibilityChecks.V1.RecommendationAsync(
    new EligibilityRecommendationRequest()
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `EligibilityRecommendationRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.PreEncounter.EligibilityChecks.V1.<a href="/src/Candid.Net/PreEncounter/EligibilityChecks/V1/V1Client.cs">VoteRecommendationAsync</a>(recommendationId, version, Vote { ... }) -> WithRawResponseTask&lt;EligibilityRecommendation&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Submit user feedback on an eligibility recommendation. The path must contain the next version number to prevent race conditions. For example, if the current version of the recommendation is n, you will need to send a request to this endpoint with `/{recommendation_id}/{n+1}/vote` to update the vote.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.PreEncounter.EligibilityChecks.V1.VoteRecommendationAsync(
    "recommendation_id",
    "version",
    new Vote { UserId = "user_id", Value = VoteValue.Upvote }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**recommendationId:** `string` 
    
</dd>
</dl>

<dl>
<dd>

**version:** `string` 
    
</dd>
</dl>

<dl>
<dd>

**request:** `Vote` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.PreEncounter.EligibilityChecks.V1.<a href="/src/Candid.Net/PreEncounter/EligibilityChecks/V1/V1Client.cs">InsuranceDiscoveryAsync</a>(InsuranceDiscoveryRequest { ... }) -> WithRawResponseTask&lt;InsuranceDiscoveryResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Sends an insurance discovery check to find potential coverage matches for a patient through Stedi.
Given patient demographics, this endpoint discovers what insurance coverages exist for the patient.
We recommend using the coverages check_insurance_discovery_passthrough API, as it allows long-running discovery requests to complete.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.PreEncounter.EligibilityChecks.V1.InsuranceDiscoveryAsync(
    new InsuranceDiscoveryRequest
    {
        Provider = new InsuranceDiscoveryProvider { Npi = "npi" },
        Subscriber = new InsuranceDiscoverySubscriber
        {
            FirstName = "first_name",
            LastName = "last_name",
        },
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `InsuranceDiscoveryRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.PreEncounter.EligibilityChecks.V1.<a href="/src/Candid.Net/PreEncounter/EligibilityChecks/V1/V1Client.cs">CoordinationOfBenefitsAsync</a>(CoordinationOfBenefitsRequest { ... }) -> WithRawResponseTask&lt;CoordinationOfBenefitsResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Sends a coordination of benefits check through Stedi to determine whether a patient has
coverage overlap across multiple payers and, if so, which payer is primary.
Medicare and Medicare Advantage plans are not supported.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.PreEncounter.EligibilityChecks.V1.CoordinationOfBenefitsAsync(
    new CoordinationOfBenefitsRequest
    {
        TradingPartnerServiceId = "trading_partner_service_id",
        Provider = new CobProvider { Npi = "npi" },
        Subscriber = new CobSubscriber
        {
            FirstName = "first_name",
            LastName = "last_name",
            DateOfBirth = "date_of_birth",
        },
        Encounter = new CobEncounter(),
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `CoordinationOfBenefitsRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.PreEncounter.EligibilityChecks.V1.<a href="/src/Candid.Net/PreEncounter/EligibilityChecks/V1/V1Client.cs">MbiLookupAsync</a>(MbiLookupRequest { ... }) -> WithRawResponseTask&lt;MbiLookupResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Looks up a patient's Medicare Beneficiary Identifier (MBI) from demographics via a 270/271
sent to one of Stedi's dedicated MBI lookup payer IDs. Requires enrollment with Stedi for
the payer ID used (MBILU with SSN, MBILUNOSSN without) before real lookups will succeed.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.PreEncounter.EligibilityChecks.V1.MbiLookupAsync(
    new MbiLookupRequest
    {
        Provider = new MbiLookupProvider { Npi = "npi" },
        Subscriber = new MbiLookupSubscriber
        {
            FirstName = "first_name",
            LastName = "last_name",
            DateOfBirth = "date_of_birth",
        },
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `MbiLookupRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## PreEncounter Images V1
<details><summary><code>client.PreEncounter.Images.V1.<a href="/src/Candid.Net/PreEncounter/Images/V1/V1Client.cs">CreateAsync</a>(MutableImage { ... }) -> WithRawResponseTask&lt;Image&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Adds an image.  VersionConflictError is returned if a front or back of this coverage already exists.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.PreEncounter.Images.V1.CreateAsync(
    new MutableImage
    {
        FileName = "file_name",
        DisplayName = "display_name",
        FileType = "file_type",
        Status = ImageStatus.Pending,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `MutableImage` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.PreEncounter.Images.V1.<a href="/src/Candid.Net/PreEncounter/Images/V1/V1Client.cs">GetAsync</a>(id) -> WithRawResponseTask&lt;Image&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Gets an image by imageId.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.PreEncounter.Images.V1.GetAsync("id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.PreEncounter.Images.V1.<a href="/src/Candid.Net/PreEncounter/Images/V1/V1Client.cs">UpdateAsync</a>(id, version, MutableImage { ... }) -> WithRawResponseTask&lt;Image&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Updates an Image.  The path must contain the most recent version to prevent races.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.PreEncounter.Images.V1.UpdateAsync(
    "id",
    "version",
    new MutableImage
    {
        FileName = "file_name",
        DisplayName = "display_name",
        FileType = "file_type",
        Status = ImageStatus.Pending,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` 
    
</dd>
</dl>

<dl>
<dd>

**version:** `string` 
    
</dd>
</dl>

<dl>
<dd>

**request:** `MutableImage` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.PreEncounter.Images.V1.<a href="/src/Candid.Net/PreEncounter/Images/V1/V1Client.cs">DeactivateAsync</a>(id, version) -> WithRawResponseTask</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Sets an Image as deactivated.  The path must contain the most recent version to prevent races.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.PreEncounter.Images.V1.DeactivateAsync("id", "version");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` 
    
</dd>
</dl>

<dl>
<dd>

**version:** `string` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.PreEncounter.Images.V1.<a href="/src/Candid.Net/PreEncounter/Images/V1/V1Client.cs">GetMultiAsync</a>(ImageGetMultiRequest { ... }) -> WithRawResponseTask&lt;IEnumerable&lt;Image&gt;&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Searches for images that match the query parameters.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.PreEncounter.Images.V1.GetMultiAsync(new ImageGetMultiRequest());
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `ImageGetMultiRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## PreEncounter Lists V1
<details><summary><code>client.PreEncounter.Lists.V1.<a href="/src/Candid.Net/PreEncounter/Lists/V1/V1Client.cs">GetPatientListAsync</a>(PatientListRequest { ... }) -> WithRawResponseTask&lt;PatientListPage&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Gets patients with dependent objects for patients that match the query parameters.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.PreEncounter.Lists.V1.GetPatientListAsync(new PatientListRequest());
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `PatientListRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.PreEncounter.Lists.V1.<a href="/src/Candid.Net/PreEncounter/Lists/V1/V1Client.cs">GetAppointmentListAsync</a>(AppointmentsGetListRequest { ... }) -> WithRawResponseTask&lt;AppointmentListPage&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Searches for appointments that match the query parameters.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.PreEncounter.Lists.V1.GetAppointmentListAsync(new AppointmentsGetListRequest());
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `AppointmentsGetListRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## PreEncounter MetadataSchemas V1
<details><summary><code>client.PreEncounter.MetadataSchemas.V1.<a href="/src/Candid.Net/PreEncounter/MetadataSchemas/V1/V1Client.cs">GetAsync</a>(id) -> WithRawResponseTask&lt;MetadataSchema&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Gets a custom metadata schema by MetadataSchemaId.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.PreEncounter.MetadataSchemas.V1.GetAsync("d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.PreEncounter.MetadataSchemas.V1.<a href="/src/Candid.Net/PreEncounter/MetadataSchemas/V1/V1Client.cs">GetAllAsync</a>(GetAllMetadataSchemasRequest { ... }) -> WithRawResponseTask&lt;MetadataSchemaPage&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Gets all custom metadata schemas for the organization, ordered by name. Defaults to page size of 100.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.PreEncounter.MetadataSchemas.V1.GetAllAsync(new GetAllMetadataSchemasRequest());
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `GetAllMetadataSchemasRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.PreEncounter.MetadataSchemas.V1.<a href="/src/Candid.Net/PreEncounter/MetadataSchemas/V1/V1Client.cs">CreateAsync</a>(MutableMetadataSchema { ... }) -> WithRawResponseTask&lt;MetadataSchema&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Creates a new custom metadata schema. Schema names must be unique within an organization.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.PreEncounter.MetadataSchemas.V1.CreateAsync(
    new MutableMetadataSchema
    {
        Name = "name",
        Fields = new List<MetadataField>()
        {
            new MetadataField { Key = "key", Type = MetadataFieldType.String },
            new MetadataField { Key = "key", Type = MetadataFieldType.String },
        },
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `MutableMetadataSchema` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.PreEncounter.MetadataSchemas.V1.<a href="/src/Candid.Net/PreEncounter/MetadataSchemas/V1/V1Client.cs">UpdateAsync</a>(id, version, MutableMetadataSchema { ... }) -> WithRawResponseTask&lt;MetadataSchema&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Updates a custom metadata schema. Updates are additive only: new fields may be added but existing fields may not be removed or have their type changed, and ENUM field value lists may be extended but not shrunk. The path must contain the most recent version to prevent races.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.PreEncounter.MetadataSchemas.V1.UpdateAsync(
    "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
    "version",
    new MutableMetadataSchema
    {
        Name = "name",
        Fields = new List<MetadataField>()
        {
            new MetadataField { Key = "key", Type = MetadataFieldType.String },
            new MetadataField { Key = "key", Type = MetadataFieldType.String },
        },
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` 
    
</dd>
</dl>

<dl>
<dd>

**version:** `string` 
    
</dd>
</dl>

<dl>
<dd>

**request:** `MutableMetadataSchema` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.PreEncounter.MetadataSchemas.V1.<a href="/src/Candid.Net/PreEncounter/MetadataSchemas/V1/V1Client.cs">DeactivateAsync</a>(id, version) -> WithRawResponseTask</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Sets a custom metadata schema as deactivated. The path must contain the most recent version to prevent races.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.PreEncounter.MetadataSchemas.V1.DeactivateAsync(
    "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
    "version"
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` 
    
</dd>
</dl>

<dl>
<dd>

**version:** `string` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.PreEncounter.MetadataSchemas.V1.<a href="/src/Candid.Net/PreEncounter/MetadataSchemas/V1/V1Client.cs">ReactivateAsync</a>(id, version) -> WithRawResponseTask</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Removes the deactivated flag for a custom metadata schema. The path must contain the most recent version to prevent races.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.PreEncounter.MetadataSchemas.V1.ReactivateAsync(
    "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
    "version"
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` 
    
</dd>
</dl>

<dl>
<dd>

**version:** `string` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## PreEncounter Notes V1
<details><summary><code>client.PreEncounter.Notes.V1.<a href="/src/Candid.Net/PreEncounter/Notes/V1/V1Client.cs">GetAsync</a>(id) -> WithRawResponseTask&lt;Note&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Gets a note by NoteId.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.PreEncounter.Notes.V1.GetAsync("id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.PreEncounter.Notes.V1.<a href="/src/Candid.Net/PreEncounter/Notes/V1/V1Client.cs">CreateAsync</a>(MutableNote { ... }) -> WithRawResponseTask&lt;Note&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Adds a new note.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.PreEncounter.Notes.V1.CreateAsync(new MutableNote { Value = "value" });
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `MutableNote` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.PreEncounter.Notes.V1.<a href="/src/Candid.Net/PreEncounter/Notes/V1/V1Client.cs">UpdateAsync</a>(id, version, MutableNote { ... }) -> WithRawResponseTask&lt;Note&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Updates a note. The path must contain the most recent version to prevent races.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.PreEncounter.Notes.V1.UpdateAsync(
    "id",
    "version",
    new MutableNote { Value = "value" }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` 
    
</dd>
</dl>

<dl>
<dd>

**version:** `string` 
    
</dd>
</dl>

<dl>
<dd>

**request:** `MutableNote` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.PreEncounter.Notes.V1.<a href="/src/Candid.Net/PreEncounter/Notes/V1/V1Client.cs">DeactivateAsync</a>(id, version) -> WithRawResponseTask</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Sets a note as deactivated.  The path must contain the most recent version to prevent races.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.PreEncounter.Notes.V1.DeactivateAsync("id", "version");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` 
    
</dd>
</dl>

<dl>
<dd>

**version:** `string` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## PreEncounter OrganizationExternalProviders V1
<details><summary><code>client.PreEncounter.OrganizationExternalProviders.V1.<a href="/src/Candid.Net/PreEncounter/OrganizationExternalProviders/V1/V1Client.cs">GetAsync</a>(id) -> WithRawResponseTask&lt;OrganizationExternalProvider&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Gets an organization external provider by ID.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.PreEncounter.OrganizationExternalProviders.V1.GetAsync(
    "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32"
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.PreEncounter.OrganizationExternalProviders.V1.<a href="/src/Candid.Net/PreEncounter/OrganizationExternalProviders/V1/V1Client.cs">GetMultiAsync</a>(OrganizationExternalProviderGetMultiRequest { ... }) -> WithRawResponseTask&lt;OrganizationExternalProviderPage&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Searches for organization external providers that match the query parameters.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.PreEncounter.OrganizationExternalProviders.V1.GetMultiAsync(
    new OrganizationExternalProviderGetMultiRequest()
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `OrganizationExternalProviderGetMultiRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.PreEncounter.OrganizationExternalProviders.V1.<a href="/src/Candid.Net/PreEncounter/OrganizationExternalProviders/V1/V1Client.cs">CreateAsync</a>(MutableOrganizationExternalProvider { ... }) -> WithRawResponseTask&lt;OrganizationExternalProvider&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Creates a new organization external provider. BadRequestError is returned when the NPI is already in use.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.PreEncounter.OrganizationExternalProviders.V1.CreateAsync(
    new MutableOrganizationExternalProvider
    {
        Name = new HumanName
        {
            Family = "family",
            Given = new List<string>() { "given", "given" },
            Use = NameUse.Usual,
        },
        Types = new List<OrganizationExternalProviderType>()
        {
            OrganizationExternalProviderType.Referring,
            OrganizationExternalProviderType.Referring,
        },
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `MutableOrganizationExternalProvider` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.PreEncounter.OrganizationExternalProviders.V1.<a href="/src/Candid.Net/PreEncounter/OrganizationExternalProviders/V1/V1Client.cs">UpdateAsync</a>(id, version, MutableOrganizationExternalProvider { ... }) -> WithRawResponseTask&lt;OrganizationExternalProvider&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Updates an organization external provider. The path must contain the next version number to prevent race conditions. For example, if the current version of the provider is n, you will need to send a request to this endpoint with `/{id}/n+1` to update the provider. Updating historic versions is not supported. BadRequestError is returned when the NPI is already in use by another provider.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.PreEncounter.OrganizationExternalProviders.V1.UpdateAsync(
    "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
    "version",
    new MutableOrganizationExternalProvider
    {
        Name = new HumanName
        {
            Family = "family",
            Given = new List<string>() { "given", "given" },
            Use = NameUse.Usual,
        },
        Types = new List<OrganizationExternalProviderType>()
        {
            OrganizationExternalProviderType.Referring,
            OrganizationExternalProviderType.Referring,
        },
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` 
    
</dd>
</dl>

<dl>
<dd>

**version:** `string` 
    
</dd>
</dl>

<dl>
<dd>

**request:** `MutableOrganizationExternalProvider` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.PreEncounter.OrganizationExternalProviders.V1.<a href="/src/Candid.Net/PreEncounter/OrganizationExternalProviders/V1/V1Client.cs">DeactivateAsync</a>(id, version) -> WithRawResponseTask</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Sets an organization external provider as deactivated. The path must contain the most recent version plus 1 to prevent race conditions. Deactivating historic versions is not supported.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.PreEncounter.OrganizationExternalProviders.V1.DeactivateAsync(
    "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
    "version"
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` 
    
</dd>
</dl>

<dl>
<dd>

**version:** `string` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.PreEncounter.OrganizationExternalProviders.V1.<a href="/src/Candid.Net/PreEncounter/OrganizationExternalProviders/V1/V1Client.cs">ReactivateAsync</a>(id, version) -> WithRawResponseTask</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Removes the deactivated flag for an organization external provider. The path must contain the most recent version plus 1 to prevent race conditions. Reactivating historic versions is not supported. BadRequestError is returned when the NPI is already in use by another active provider.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.PreEncounter.OrganizationExternalProviders.V1.ReactivateAsync(
    "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
    "version"
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` 
    
</dd>
</dl>

<dl>
<dd>

**version:** `string` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.PreEncounter.OrganizationExternalProviders.V1.<a href="/src/Candid.Net/PreEncounter/OrganizationExternalProviders/V1/V1Client.cs">ScanAsync</a>(OrganizationExternalProviderScanRequest { ... }) -> WithRawResponseTask&lt;IEnumerable&lt;OrganizationExternalProvider&gt;&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Scans up to 1000 organization external provider updates. The since query parameter is inclusive, and the result list is ordered by updatedAt ascending.

**Polling Pattern:**
To continuously poll for updates without gaps:
1. Make your initial request with a `since` timestamp (e.g., `since=2020-01-01T13:00:00.000Z`)
2. The API returns 100 by default and up to 1000 records, sorted by `updated_at` ascending
3. Find the `updated_at` value from the last record in the response
4. Use that `updated_at` value as the `since` parameter in your next request
5. Repeat steps 2-4 to ingest updates until you receive an empty list

**Important Notes:**
- The `since` parameter is inclusive, so you may receive the last record from the previous batch again (you can deduplicate by ID and version)
- All records include `updated_at`, `id`, `version`, `deactivated`, and `updating_user` fields for tracking changes
- Timestamps have millisecond resolution for precise ordering
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.PreEncounter.OrganizationExternalProviders.V1.ScanAsync(
    new OrganizationExternalProviderScanRequest
    {
        Since = new DateTime(2024, 01, 15, 09, 30, 00, 000),
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `OrganizationExternalProviderScanRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## PreEncounter PatientMerges V1
<details><summary><code>client.PreEncounter.PatientMerges.V1.<a href="/src/Candid.Net/PreEncounter/PatientMerges/V1/V1Client.cs">CreateAsync</a>(MutablePatientMerge { ... }) -> WithRawResponseTask&lt;PatientMerge&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Creates a new patient merge record.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.PreEncounter.PatientMerges.V1.CreateAsync(
    new MutablePatientMerge
    {
        AlternativePatientMrn = "alternative_patient_mrn",
        PrimaryPatientMrn = "primary_patient_mrn",
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `MutablePatientMerge` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.PreEncounter.PatientMerges.V1.<a href="/src/Candid.Net/PreEncounter/PatientMerges/V1/V1Client.cs">GetStatusAsync</a>(mrnOrId) -> WithRawResponseTask&lt;PatientMergeStatus&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Gets the merge status for a patient by patient ID or mrn. If the provided value is a valid UUID, it will be treated as a patient ID. Otherwise, it will be treated as an MRN.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.PreEncounter.PatientMerges.V1.GetStatusAsync("mrn_or_id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**mrnOrId:** `string` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.PreEncounter.PatientMerges.V1.<a href="/src/Candid.Net/PreEncounter/PatientMerges/V1/V1Client.cs">GetAllByMrnAsync</a>(mrn) -> WithRawResponseTask&lt;IEnumerable&lt;PatientMerge&gt;&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Gets all patient merge records that have the given mrn.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.PreEncounter.PatientMerges.V1.GetAllByMrnAsync("mrn");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**mrn:** `string` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.PreEncounter.PatientMerges.V1.<a href="/src/Candid.Net/PreEncounter/PatientMerges/V1/V1Client.cs">DeactivateAsync</a>(id, version) -> WithRawResponseTask</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Deactivates a patient merge record. Path must contain next version.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.PreEncounter.PatientMerges.V1.DeactivateAsync("id", "version");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` 
    
</dd>
</dl>

<dl>
<dd>

**version:** `string` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.PreEncounter.PatientMerges.V1.<a href="/src/Candid.Net/PreEncounter/PatientMerges/V1/V1Client.cs">ScanAsync</a>(PatientMergeScanRequest { ... }) -> WithRawResponseTask&lt;IEnumerable&lt;PatientMerge&gt;&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Scans up to 1000 patient merge updates. The since query parameter is inclusive, and the result list is ordered by updatedAt ascending.

**Polling Pattern:**
To continuously poll for updates without gaps:
1. Make your initial request with a `since` timestamp (e.g., `since=2020-01-01T13:00:00.000Z`)
2. The API returns 100 by default and up to 1000 patient merge records, sorted by `updated_at` ascending
3. Find the `updated_at` value from the last record in the response
4. Use that `updated_at` value as the `since` parameter in your next request
5. Repeat steps 2-4 to ingest updates until you receive an empty list

**Important Notes:**
- The `since` parameter is inclusive, so you may receive the last record from the previous batch again (you can deduplicate by ID and version)
- All patient merge records include `updated_at`, `id`, `version`, `deactivated`, and `updating_user` fields for tracking changes
- Timestamps have millisecond resolution for precise ordering
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.PreEncounter.PatientMerges.V1.ScanAsync(
    new PatientMergeScanRequest { Since = new DateTime(2024, 01, 15, 09, 30, 00, 000) }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `PatientMergeScanRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.PreEncounter.PatientMerges.V1.<a href="/src/Candid.Net/PreEncounter/PatientMerges/V1/V1Client.cs">SearchAsync</a>(PatientMergeSearchRequest { ... }) -> WithRawResponseTask&lt;PatientMergePage&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Returns a page of patient merge records for the given MRNs. A merge is included
when the MRN matches either the alternative or the primary patient MRN.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.PreEncounter.PatientMerges.V1.SearchAsync(
    new PatientMergeSearchRequest
    {
        Mrns = new List<string>() { "mrns", "mrns" },
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `PatientMergeSearchRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## PreEncounter Patients V1
<details><summary><code>client.PreEncounter.Patients.V1.<a href="/src/Candid.Net/PreEncounter/Patients/V1/V1Client.cs">CreateAsync</a>(CreatePatientRequest { ... }) -> WithRawResponseTask&lt;Patient&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Adds a patient.  VersionConflictError is returned when the patient's external ID is already in use.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.PreEncounter.Patients.V1.CreateAsync(
    new CreatePatientRequest
    {
        Body = new MutablePatient
        {
            Name = new HumanName
            {
                Family = "family",
                Given = new List<string>() { "given", "given" },
                Use = NameUse.Usual,
            },
            OtherNames = new List<HumanName>()
            {
                new HumanName
                {
                    Family = "family",
                    Given = new List<string>() { "given", "given" },
                    Use = NameUse.Usual,
                },
                new HumanName
                {
                    Family = "family",
                    Given = new List<string>() { "given", "given" },
                    Use = NameUse.Usual,
                },
            },
            BirthDate = new DateOnly(2023, 1, 15),
            BiologicalSex = Sex.Female,
            PrimaryAddress = new global::Candid.Net.PreEncounter.Common.Address
            {
                Use = AddressUse.Home,
                Line = new List<string>() { "line", "line" },
                City = "city",
                State = "state",
                PostalCode = "postal_code",
                Country = "country",
            },
            OtherAddresses = new List<global::Candid.Net.PreEncounter.Common.Address>()
            {
                new global::Candid.Net.PreEncounter.Common.Address
                {
                    Use = AddressUse.Home,
                    Line = new List<string>() { "line", "line" },
                    City = "city",
                    State = "state",
                    PostalCode = "postal_code",
                    Country = "country",
                },
                new global::Candid.Net.PreEncounter.Common.Address
                {
                    Use = AddressUse.Home,
                    Line = new List<string>() { "line", "line" },
                    City = "city",
                    State = "state",
                    PostalCode = "postal_code",
                    Country = "country",
                },
            },
            OtherTelecoms = new List<ContactPoint>()
            {
                new ContactPoint { Value = "value", Use = ContactPointUse.Home },
                new ContactPoint { Value = "value", Use = ContactPointUse.Home },
            },
            Contacts = new List<Contact>()
            {
                new Contact
                {
                    Relationship = new List<Relationship>()
                    {
                        Relationship.Self,
                        Relationship.Self,
                    },
                    Name = new HumanName
                    {
                        Family = "family",
                        Given = new List<string>() { "given", "given" },
                        Use = NameUse.Usual,
                    },
                    Telecoms = new List<ContactPoint>()
                    {
                        new ContactPoint { Value = "value", Use = ContactPointUse.Home },
                        new ContactPoint { Value = "value", Use = ContactPointUse.Home },
                    },
                    Addresses = new List<global::Candid.Net.PreEncounter.Common.Address>()
                    {
                        new global::Candid.Net.PreEncounter.Common.Address
                        {
                            Use = AddressUse.Home,
                            Line = new List<string>() { "line", "line" },
                            City = "city",
                            State = "state",
                            PostalCode = "postal_code",
                            Country = "country",
                        },
                        new global::Candid.Net.PreEncounter.Common.Address
                        {
                            Use = AddressUse.Home,
                            Line = new List<string>() { "line", "line" },
                            City = "city",
                            State = "state",
                            PostalCode = "postal_code",
                            Country = "country",
                        },
                    },
                },
                new Contact
                {
                    Relationship = new List<Relationship>()
                    {
                        Relationship.Self,
                        Relationship.Self,
                    },
                    Name = new HumanName
                    {
                        Family = "family",
                        Given = new List<string>() { "given", "given" },
                        Use = NameUse.Usual,
                    },
                    Telecoms = new List<ContactPoint>()
                    {
                        new ContactPoint { Value = "value", Use = ContactPointUse.Home },
                        new ContactPoint { Value = "value", Use = ContactPointUse.Home },
                    },
                    Addresses = new List<global::Candid.Net.PreEncounter.Common.Address>()
                    {
                        new global::Candid.Net.PreEncounter.Common.Address
                        {
                            Use = AddressUse.Home,
                            Line = new List<string>() { "line", "line" },
                            City = "city",
                            State = "state",
                            PostalCode = "postal_code",
                            Country = "country",
                        },
                        new global::Candid.Net.PreEncounter.Common.Address
                        {
                            Use = AddressUse.Home,
                            Line = new List<string>() { "line", "line" },
                            City = "city",
                            State = "state",
                            PostalCode = "postal_code",
                            Country = "country",
                        },
                    },
                },
            },
            GeneralPractitioners = new List<ExternalProvider>()
            {
                new ExternalProvider
                {
                    Name = new HumanName
                    {
                        Family = "family",
                        Given = new List<string>() { "given", "given" },
                        Use = NameUse.Usual,
                    },
                    Telecoms = new List<ContactPoint>()
                    {
                        new ContactPoint { Value = "value", Use = ContactPointUse.Home },
                        new ContactPoint { Value = "value", Use = ContactPointUse.Home },
                    },
                },
                new ExternalProvider
                {
                    Name = new HumanName
                    {
                        Family = "family",
                        Given = new List<string>() { "given", "given" },
                        Use = NameUse.Usual,
                    },
                    Telecoms = new List<ContactPoint>()
                    {
                        new ContactPoint { Value = "value", Use = ContactPointUse.Home },
                        new ContactPoint { Value = "value", Use = ContactPointUse.Home },
                    },
                },
            },
            FilingOrder = new FilingOrder
            {
                Coverages = new List<string>()
                {
                    "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
                    "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
                },
            },
        },
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `CreatePatientRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.PreEncounter.Patients.V1.<a href="/src/Candid.Net/PreEncounter/Patients/V1/V1Client.cs">CreateWithMrnAsync</a>(CreatePatientWithMrnRequest { ... }) -> WithRawResponseTask&lt;Patient&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Adds a patient and hydrates their MRN with a pre-existing MRN.  Once this patient is created their MRN will not be editable. BadRequestError is returned when the MRN is greater than 20 characters. VersionConflictError is returned when the patient's external ID is already in use.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.PreEncounter.Patients.V1.CreateWithMrnAsync(
    new CreatePatientWithMrnRequest
    {
        Body = new MutablePatientWithMrn
        {
            Mrn = "mrn",
            Name = new HumanName
            {
                Family = "family",
                Given = new List<string>() { "given", "given" },
                Use = NameUse.Usual,
            },
            OtherNames = new List<HumanName>()
            {
                new HumanName
                {
                    Family = "family",
                    Given = new List<string>() { "given", "given" },
                    Use = NameUse.Usual,
                },
                new HumanName
                {
                    Family = "family",
                    Given = new List<string>() { "given", "given" },
                    Use = NameUse.Usual,
                },
            },
            BirthDate = new DateOnly(2023, 1, 15),
            BiologicalSex = Sex.Female,
            PrimaryAddress = new global::Candid.Net.PreEncounter.Common.Address
            {
                Use = AddressUse.Home,
                Line = new List<string>() { "line", "line" },
                City = "city",
                State = "state",
                PostalCode = "postal_code",
                Country = "country",
            },
            OtherAddresses = new List<global::Candid.Net.PreEncounter.Common.Address>()
            {
                new global::Candid.Net.PreEncounter.Common.Address
                {
                    Use = AddressUse.Home,
                    Line = new List<string>() { "line", "line" },
                    City = "city",
                    State = "state",
                    PostalCode = "postal_code",
                    Country = "country",
                },
                new global::Candid.Net.PreEncounter.Common.Address
                {
                    Use = AddressUse.Home,
                    Line = new List<string>() { "line", "line" },
                    City = "city",
                    State = "state",
                    PostalCode = "postal_code",
                    Country = "country",
                },
            },
            OtherTelecoms = new List<ContactPoint>()
            {
                new ContactPoint { Value = "value", Use = ContactPointUse.Home },
                new ContactPoint { Value = "value", Use = ContactPointUse.Home },
            },
            Contacts = new List<Contact>()
            {
                new Contact
                {
                    Relationship = new List<Relationship>()
                    {
                        Relationship.Self,
                        Relationship.Self,
                    },
                    Name = new HumanName
                    {
                        Family = "family",
                        Given = new List<string>() { "given", "given" },
                        Use = NameUse.Usual,
                    },
                    Telecoms = new List<ContactPoint>()
                    {
                        new ContactPoint { Value = "value", Use = ContactPointUse.Home },
                        new ContactPoint { Value = "value", Use = ContactPointUse.Home },
                    },
                    Addresses = new List<global::Candid.Net.PreEncounter.Common.Address>()
                    {
                        new global::Candid.Net.PreEncounter.Common.Address
                        {
                            Use = AddressUse.Home,
                            Line = new List<string>() { "line", "line" },
                            City = "city",
                            State = "state",
                            PostalCode = "postal_code",
                            Country = "country",
                        },
                        new global::Candid.Net.PreEncounter.Common.Address
                        {
                            Use = AddressUse.Home,
                            Line = new List<string>() { "line", "line" },
                            City = "city",
                            State = "state",
                            PostalCode = "postal_code",
                            Country = "country",
                        },
                    },
                },
                new Contact
                {
                    Relationship = new List<Relationship>()
                    {
                        Relationship.Self,
                        Relationship.Self,
                    },
                    Name = new HumanName
                    {
                        Family = "family",
                        Given = new List<string>() { "given", "given" },
                        Use = NameUse.Usual,
                    },
                    Telecoms = new List<ContactPoint>()
                    {
                        new ContactPoint { Value = "value", Use = ContactPointUse.Home },
                        new ContactPoint { Value = "value", Use = ContactPointUse.Home },
                    },
                    Addresses = new List<global::Candid.Net.PreEncounter.Common.Address>()
                    {
                        new global::Candid.Net.PreEncounter.Common.Address
                        {
                            Use = AddressUse.Home,
                            Line = new List<string>() { "line", "line" },
                            City = "city",
                            State = "state",
                            PostalCode = "postal_code",
                            Country = "country",
                        },
                        new global::Candid.Net.PreEncounter.Common.Address
                        {
                            Use = AddressUse.Home,
                            Line = new List<string>() { "line", "line" },
                            City = "city",
                            State = "state",
                            PostalCode = "postal_code",
                            Country = "country",
                        },
                    },
                },
            },
            GeneralPractitioners = new List<ExternalProvider>()
            {
                new ExternalProvider
                {
                    Name = new HumanName
                    {
                        Family = "family",
                        Given = new List<string>() { "given", "given" },
                        Use = NameUse.Usual,
                    },
                    Telecoms = new List<ContactPoint>()
                    {
                        new ContactPoint { Value = "value", Use = ContactPointUse.Home },
                        new ContactPoint { Value = "value", Use = ContactPointUse.Home },
                    },
                },
                new ExternalProvider
                {
                    Name = new HumanName
                    {
                        Family = "family",
                        Given = new List<string>() { "given", "given" },
                        Use = NameUse.Usual,
                    },
                    Telecoms = new List<ContactPoint>()
                    {
                        new ContactPoint { Value = "value", Use = ContactPointUse.Home },
                        new ContactPoint { Value = "value", Use = ContactPointUse.Home },
                    },
                },
            },
            FilingOrder = new FilingOrder
            {
                Coverages = new List<string>()
                {
                    "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
                    "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
                },
            },
        },
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `CreatePatientWithMrnRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.PreEncounter.Patients.V1.<a href="/src/Candid.Net/PreEncounter/Patients/V1/V1Client.cs">GetMultiAsync</a>(PatientsSearchRequestPaginated { ... }) -> WithRawResponseTask&lt;PatientPage&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Searches for patients that match the query parameters.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.PreEncounter.Patients.V1.GetMultiAsync(new PatientsSearchRequestPaginated());
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `PatientsSearchRequestPaginated` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.PreEncounter.Patients.V1.<a href="/src/Candid.Net/PreEncounter/Patients/V1/V1Client.cs">SearchProvidersAsync</a>(SearchProvidersRequest { ... }) -> WithRawResponseTask&lt;IEnumerable&lt;ExternalProvider&gt;&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Searches for referring providers that match the query parameters.  The search is case-insensitive, supports fuzzy matching, and matches against provider name and NPI. The search criteria must be an alphanumeric string, and the search is limited to the first 20 results.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.PreEncounter.Patients.V1.SearchProvidersAsync(
    new SearchProvidersRequest { SearchCriteria = "search_criteria" }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `SearchProvidersRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.PreEncounter.Patients.V1.<a href="/src/Candid.Net/PreEncounter/Patients/V1/V1Client.cs">GetAsync</a>(id) -> WithRawResponseTask&lt;Patient&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Gets a patient.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.PreEncounter.Patients.V1.GetAsync("id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.PreEncounter.Patients.V1.<a href="/src/Candid.Net/PreEncounter/Patients/V1/V1Client.cs">GetByMrnAsync</a>(mrn) -> WithRawResponseTask&lt;Patient&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Gets a patient by mrn.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.PreEncounter.Patients.V1.GetByMrnAsync("mrn");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**mrn:** `string` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.PreEncounter.Patients.V1.<a href="/src/Candid.Net/PreEncounter/Patients/V1/V1Client.cs">GetHistoryAsync</a>(id) -> WithRawResponseTask&lt;IEnumerable&lt;Patient&gt;&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Gets a patient along with it's full history.  The return list is ordered by version ascending.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.PreEncounter.Patients.V1.GetHistoryAsync("id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.PreEncounter.Patients.V1.<a href="/src/Candid.Net/PreEncounter/Patients/V1/V1Client.cs">GetCoverageSnapshotAsync</a>(id, GetCoverageSnapshotRequest { ... }) -> WithRawResponseTask&lt;PatientCoverageSnapshot&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Gets a patient along with their coverages at a specific point in time. Note that the date passed in is only used to determine what the filing order was for that patient during that time. The actual data returned will always be the latest version of the patient and coverages.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.PreEncounter.Patients.V1.GetCoverageSnapshotAsync(
    "id",
    new GetCoverageSnapshotRequest()
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` 
    
</dd>
</dl>

<dl>
<dd>

**request:** `GetCoverageSnapshotRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.PreEncounter.Patients.V1.<a href="/src/Candid.Net/PreEncounter/Patients/V1/V1Client.cs">GetEligibilityTimelineAsync</a>(id, GetEligibilityTimelineRequest { ... }) -> WithRawResponseTask&lt;EligibilityTimelinePage&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Gets a patient's eligibility audit timeline, newest-first.  Org-scoped and keyset-paginated.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.PreEncounter.Patients.V1.GetEligibilityTimelineAsync(
    "id",
    new GetEligibilityTimelineRequest()
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` 
    
</dd>
</dl>

<dl>
<dd>

**request:** `GetEligibilityTimelineRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.PreEncounter.Patients.V1.<a href="/src/Candid.Net/PreEncounter/Patients/V1/V1Client.cs">UpdateAsync</a>(id, version, MutablePatient { ... }) -> WithRawResponseTask&lt;Patient&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Updates a patient. The path must contain the next version number to prevent race conditions. For example, if the current version of the patient is n, you will need to send a request to this endpoint with `/{id}/n+1` to update the patient. Updating historic versions is not supported.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.PreEncounter.Patients.V1.UpdateAsync(
    "id",
    "version",
    new MutablePatient
    {
        Name = new HumanName
        {
            Family = "family",
            Given = new List<string>() { "given", "given" },
            Use = NameUse.Usual,
        },
        OtherNames = new List<HumanName>()
        {
            new HumanName
            {
                Family = "family",
                Given = new List<string>() { "given", "given" },
                Use = NameUse.Usual,
            },
            new HumanName
            {
                Family = "family",
                Given = new List<string>() { "given", "given" },
                Use = NameUse.Usual,
            },
        },
        BirthDate = new DateOnly(2023, 1, 15),
        BiologicalSex = Sex.Female,
        PrimaryAddress = new global::Candid.Net.PreEncounter.Common.Address
        {
            Use = AddressUse.Home,
            Line = new List<string>() { "line", "line" },
            City = "city",
            State = "state",
            PostalCode = "postal_code",
            Country = "country",
        },
        OtherAddresses = new List<global::Candid.Net.PreEncounter.Common.Address>()
        {
            new global::Candid.Net.PreEncounter.Common.Address
            {
                Use = AddressUse.Home,
                Line = new List<string>() { "line", "line" },
                City = "city",
                State = "state",
                PostalCode = "postal_code",
                Country = "country",
            },
            new global::Candid.Net.PreEncounter.Common.Address
            {
                Use = AddressUse.Home,
                Line = new List<string>() { "line", "line" },
                City = "city",
                State = "state",
                PostalCode = "postal_code",
                Country = "country",
            },
        },
        OtherTelecoms = new List<ContactPoint>()
        {
            new ContactPoint { Value = "value", Use = ContactPointUse.Home },
            new ContactPoint { Value = "value", Use = ContactPointUse.Home },
        },
        Contacts = new List<Contact>()
        {
            new Contact
            {
                Relationship = new List<Relationship>() { Relationship.Self, Relationship.Self },
                Name = new HumanName
                {
                    Family = "family",
                    Given = new List<string>() { "given", "given" },
                    Use = NameUse.Usual,
                },
                Telecoms = new List<ContactPoint>()
                {
                    new ContactPoint { Value = "value", Use = ContactPointUse.Home },
                    new ContactPoint { Value = "value", Use = ContactPointUse.Home },
                },
                Addresses = new List<global::Candid.Net.PreEncounter.Common.Address>()
                {
                    new global::Candid.Net.PreEncounter.Common.Address
                    {
                        Use = AddressUse.Home,
                        Line = new List<string>() { "line", "line" },
                        City = "city",
                        State = "state",
                        PostalCode = "postal_code",
                        Country = "country",
                    },
                    new global::Candid.Net.PreEncounter.Common.Address
                    {
                        Use = AddressUse.Home,
                        Line = new List<string>() { "line", "line" },
                        City = "city",
                        State = "state",
                        PostalCode = "postal_code",
                        Country = "country",
                    },
                },
            },
            new Contact
            {
                Relationship = new List<Relationship>() { Relationship.Self, Relationship.Self },
                Name = new HumanName
                {
                    Family = "family",
                    Given = new List<string>() { "given", "given" },
                    Use = NameUse.Usual,
                },
                Telecoms = new List<ContactPoint>()
                {
                    new ContactPoint { Value = "value", Use = ContactPointUse.Home },
                    new ContactPoint { Value = "value", Use = ContactPointUse.Home },
                },
                Addresses = new List<global::Candid.Net.PreEncounter.Common.Address>()
                {
                    new global::Candid.Net.PreEncounter.Common.Address
                    {
                        Use = AddressUse.Home,
                        Line = new List<string>() { "line", "line" },
                        City = "city",
                        State = "state",
                        PostalCode = "postal_code",
                        Country = "country",
                    },
                    new global::Candid.Net.PreEncounter.Common.Address
                    {
                        Use = AddressUse.Home,
                        Line = new List<string>() { "line", "line" },
                        City = "city",
                        State = "state",
                        PostalCode = "postal_code",
                        Country = "country",
                    },
                },
            },
        },
        GeneralPractitioners = new List<ExternalProvider>()
        {
            new ExternalProvider
            {
                Name = new HumanName
                {
                    Family = "family",
                    Given = new List<string>() { "given", "given" },
                    Use = NameUse.Usual,
                },
                Telecoms = new List<ContactPoint>()
                {
                    new ContactPoint { Value = "value", Use = ContactPointUse.Home },
                    new ContactPoint { Value = "value", Use = ContactPointUse.Home },
                },
            },
            new ExternalProvider
            {
                Name = new HumanName
                {
                    Family = "family",
                    Given = new List<string>() { "given", "given" },
                    Use = NameUse.Usual,
                },
                Telecoms = new List<ContactPoint>()
                {
                    new ContactPoint { Value = "value", Use = ContactPointUse.Home },
                    new ContactPoint { Value = "value", Use = ContactPointUse.Home },
                },
            },
        },
        FilingOrder = new FilingOrder
        {
            Coverages = new List<string>()
            {
                "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
                "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
            },
        },
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` 
    
</dd>
</dl>

<dl>
<dd>

**version:** `string` 
    
</dd>
</dl>

<dl>
<dd>

**request:** `MutablePatient` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.PreEncounter.Patients.V1.<a href="/src/Candid.Net/PreEncounter/Patients/V1/V1Client.cs">DeactivateAsync</a>(id, version) -> WithRawResponseTask</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Sets a patient as deactivated.  The path must contain the most recent version plus 1 to prevent race conditions.  Deactivating historic versions is not supported.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.PreEncounter.Patients.V1.DeactivateAsync("id", "version");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` 
    
</dd>
</dl>

<dl>
<dd>

**version:** `string` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.PreEncounter.Patients.V1.<a href="/src/Candid.Net/PreEncounter/Patients/V1/V1Client.cs">ReactivateAsync</a>(id, version) -> WithRawResponseTask</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Removes the deactivated flag for a patient.  The path must contain the most recent version plus 1 to prevent race conditions.  Reactivating historic versions is not supported.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.PreEncounter.Patients.V1.ReactivateAsync("id", "version");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` 
    
</dd>
</dl>

<dl>
<dd>

**version:** `string` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.PreEncounter.Patients.V1.<a href="/src/Candid.Net/PreEncounter/Patients/V1/V1Client.cs">SearchAsync</a>(PatientGetMultiRequest { ... }) -> WithRawResponseTask&lt;IEnumerable&lt;Patient&gt;&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Returns a list of Patients based on the search criteria.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.PreEncounter.Patients.V1.SearchAsync(new PatientGetMultiRequest());
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `PatientGetMultiRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.PreEncounter.Patients.V1.<a href="/src/Candid.Net/PreEncounter/Patients/V1/V1Client.cs">ScanAsync</a>(PatientScanRequest { ... }) -> WithRawResponseTask&lt;IEnumerable&lt;Patient&gt;&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Scans up to 1000 patient updates. The since query parameter is inclusive, and the result list is ordered by updatedAt ascending.

**Polling Pattern:**
To continuously poll for updates without gaps:
1. Make your initial request with a `since` timestamp (e.g., `since=2020-01-01T13:00:00.000Z`)
2. The API returns 100 by default and up to 1000 patient records, sorted by `updated_at` ascending
3. Find the `updated_at` value from the last record in the response
4. Use that `updated_at` value as the `since` parameter in your next request
5. Repeat steps 2-4 to ingest updates until you receive an empty list

**Important Notes:**
- The `since` parameter is inclusive, so you may receive the last record from the previous batch again (you can deduplicate by ID and version)
- All patient records include `updated_at`, `id`, `version`, `deactivated`, and `updating_user` fields for tracking changes
- Timestamps have millisecond resolution for precise ordering
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.PreEncounter.Patients.V1.ScanAsync(
    new PatientScanRequest { Since = new DateTime(2024, 01, 15, 09, 30, 00, 000) }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `PatientScanRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## PreEncounter Tags V1
<details><summary><code>client.PreEncounter.Tags.V1.<a href="/src/Candid.Net/PreEncounter/Tags/V1/V1Client.cs">GetAsync</a>(id) -> WithRawResponseTask&lt;Tag&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Gets a tag by TagId.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.PreEncounter.Tags.V1.GetAsync("id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.PreEncounter.Tags.V1.<a href="/src/Candid.Net/PreEncounter/Tags/V1/V1Client.cs">GetAllAsync</a>(GetAllTagsRequest { ... }) -> WithRawResponseTask&lt;TagPage&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Gets all tags. Defaults to page size of 1000.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.PreEncounter.Tags.V1.GetAllAsync(new GetAllTagsRequest());
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `GetAllTagsRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.PreEncounter.Tags.V1.<a href="/src/Candid.Net/PreEncounter/Tags/V1/V1Client.cs">CreateAsync</a>(MutableTag { ... }) -> WithRawResponseTask&lt;Tag&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Adds a new tag if it does not already exist, otherwise, returns the existing tag.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.PreEncounter.Tags.V1.CreateAsync(new MutableTag { Value = "value" });
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `MutableTag` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.PreEncounter.Tags.V1.<a href="/src/Candid.Net/PreEncounter/Tags/V1/V1Client.cs">UpdateAsync</a>(id, version, MutableTag { ... }) -> WithRawResponseTask&lt;Tag&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Updates a tag. The path must contain the most recent version to prevent races.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.PreEncounter.Tags.V1.UpdateAsync("id", "version", new MutableTag { Value = "value" });
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` 
    
</dd>
</dl>

<dl>
<dd>

**version:** `string` 
    
</dd>
</dl>

<dl>
<dd>

**request:** `MutableTag` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.PreEncounter.Tags.V1.<a href="/src/Candid.Net/PreEncounter/Tags/V1/V1Client.cs">DeactivateAsync</a>(id, version) -> WithRawResponseTask</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Sets a tag as deactivated.  The path must contain the most recent version to prevent races.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.PreEncounter.Tags.V1.DeactivateAsync("id", "version");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` 
    
</dd>
</dl>

<dl>
<dd>

**version:** `string` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Diagnoses
<details><summary><code>client.Diagnoses.<a href="/src/Candid.Net/Diagnoses/DiagnosesClient.cs">CreateAsync</a>(StandaloneDiagnosisCreate { ... }) -> WithRawResponseTask&lt;Diagnosis&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Creates a new diagnosis for an encounter
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Diagnoses.CreateAsync(
    new StandaloneDiagnosisCreate
    {
        EncounterId = "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
        CodeType = DiagnosisTypeCode.Abf,
        Code = "code",
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `StandaloneDiagnosisCreate` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Diagnoses.<a href="/src/Candid.Net/Diagnoses/DiagnosesClient.cs">UpdateAsync</a>(diagnosisId, DiagnosisUpdate { ... }) -> WithRawResponseTask&lt;Diagnosis&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Updates the diagnosis record matching the provided `diagnosis_id`
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Diagnoses.UpdateAsync("d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32", new DiagnosisUpdate());
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**diagnosisId:** `string` 
    
</dd>
</dl>

<dl>
<dd>

**request:** `DiagnosisUpdate` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Diagnoses.<a href="/src/Candid.Net/Diagnoses/DiagnosesClient.cs">DeleteAsync</a>(diagnosisId) -> WithRawResponseTask</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Deletes the diagnosis record associated with the provided `diagnosis_id`
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Diagnoses.DeleteAsync("d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**diagnosisId:** `string` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

