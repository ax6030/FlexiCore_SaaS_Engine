# FlexiCore SaaS Form Builder - 專案開發計畫

> 最後更新：2026-04-16（更新：多租戶改為 Subdomain + Traefik 方案）

---

## 一、專案目標

建立一個多租戶自定義表單 SaaS 平台，類似 Google Forms / Typeform。
每個租戶可自行定義欄位，資料以 MongoDB 靈活儲存，支援動態欄位索引查詢。

---

## 二、技術棧

### Backend
| 項目 | 選擇 |
|------|------|
| 框架 | ASP.NET Core 10.0 Web API |
| 資料庫 | MongoDB（官方 MongoDB.Driver） |
| 認證 | JWT + Refresh Token |
| 即時通訊 | SignalR |
| 驗證 | FluentValidation |
| 測試 | xUnit（Unit Test + Integration Test） |
| 架構模式 | Clean Architecture + CQRS（MediatR） |

### Frontend
| 項目 | 選擇 |
|------|------|
| 框架 | Vue 3 + Composition API |
| 狀態管理 | Pinia |
| UI 元件庫 | Element Plus |
| 表單驗證 | vee-validate + zod |
| HTTP Client | Axios |
| 建構工具 | Vite |

### 基礎設施
| 項目 | 選擇 |
|------|------|
| 容器化 | Docker + docker-compose |
| 反向代理 | Traefik（處理 Wildcard Subdomain + 自動 SSL） |
| 雲端 | 不強制（支援本機 / VPS / 雲端） |
| CI/CD（主要） | Jenkins |
| CI/CD（學習） | GitHub Actions |
| 弱點掃描 | OWASP Dependency-Check（開源） |
| 版本控制 | Git（main / develop / feature 分支） |

---

## 三、多租戶設計

### 策略：Shared Database + TenantId 欄位 + Subdomain 識別
- 所有租戶共用同一個 MongoDB Database
- 每份 Document 都含 `tenantId` 欄位
- 租戶識別採用 **Subdomain-based**：`tenantA.app.com`
- 由 **Traefik** 容器作為反向代理，處理 Wildcard DNS 路由與 SSL

### 環境對應

| 環境 | 網址格式 | DNS 設定 |
|------|---------|---------|
| 本地開發 | `tenantA.lvh.me:80` | 免設定（`*.lvh.me` 自動解析至 127.0.0.1） |
| 生產環境 | `tenantA.app.com` | DNS Provider 設 `*.app.com → 伺服器 IP` |

### 架構流程
```
[*.app.com DNS] → [Traefik 容器] → 讀取 Host Header → [API 容器]
                                                      → [Frontend 容器]
```

### TenantResolutionMiddleware
```csharp
// 從 Host Header 解析 tenantId
// tenantA.app.com   → "tenantA"
// tenantA.lvh.me    → "tenantA"
app.Use(async (context, next) =>
{
    var host = context.Request.Host.Host; // e.g. "tenantA.app.com"
    var parts = host.Split('.');
    if (parts.Length >= 3) // 確保有 subdomain
    {
        var tenantId = parts[0];
        context.Items["TenantId"] = tenantId;
    }
    await next();
});
```

---

## 四、MongoDB Schema 設計

### Collection：`form_definitions`（表單定義）
```json
{
  "_id": "form_abc123",
  "tenantId": "tenant_A",
  "name": "客戶訂單表",
  "description": "收集訂單資訊",
  "fields": [
    {
      "key": "shoe_size",
      "label": "鞋子尺寸",
      "type": "number",
      "required": true,
      "validation": { "min": 20, "max": 50 }
    },
    {
      "key": "color",
      "label": "顏色",
      "type": "select",
      "required": true,
      "options": ["紅", "藍", "黑"]
    }
  ],
  "isPublished": true,
  "createdAt": "2026-04-16T00:00:00Z",
  "updatedAt": "2026-04-16T00:00:00Z"
}
```

### Collection：`form_responses`（表單回應）
```json
{
  "_id": "resp_xyz",
  "tenantId": "tenant_A",
  "formId": "form_abc123",
  "submittedAt": "2026-04-16T10:00:00Z",
  "submitterInfo": {
    "ip": "192.168.1.1",
    "userAgent": "Mozilla/5.0..."
  },
  "data": {
    "shoe_size": 42,
    "color": "紅"
  }
}
```

### Collection：`tenants`（租戶）
```json
{
  "_id": "tenant_A",
  "name": "A 公司",
  "email": "admin@company-a.com",
  "plan": "free",
  "createdAt": "2026-04-16T00:00:00Z",
  "isActive": true
}
```

### MongoDB 索引
```javascript
// Wildcard Index（動態欄位萬用索引）- MongoDB 核心特色
db.form_responses.createIndex({ "tenantId": 1, "formId": 1, "data.$**": 1 })

// 常用查詢索引
db.form_responses.createIndex({ "tenantId": 1, "formId": 1, "submittedAt": -1 })
db.form_definitions.createIndex({ "tenantId": 1, "isPublished": 1 })
```

---

## 五、專案結構

```
FlexiCore_SaaS_Engine/
├── src/
│   ├── FlexiCore.Api/                    # ASP.NET Core 10 Web API
│   │   ├── Controllers/
│   │   │   ├── AuthController.cs
│   │   │   ├── FormController.cs
│   │   │   ├── ResponseController.cs
│   │   │   └── TenantController.cs
│   │   ├── Middleware/
│   │   │   └── TenantResolutionMiddleware.cs
│   │   ├── Hubs/
│   │   │   └── ResponseHub.cs            # SignalR Hub
│   │   └── Program.cs
│   │
│   ├── FlexiCore.Application/            # 業務邏輯 (CQRS + MediatR)
│   │   ├── Forms/
│   │   │   ├── Commands/
│   │   │   │   ├── CreateFormCommand.cs
│   │   │   │   └── PublishFormCommand.cs
│   │   │   └── Queries/
│   │   │       └── GetFormByIdQuery.cs
│   │   ├── Responses/
│   │   │   └── Commands/
│   │   │       └── SubmitResponseCommand.cs
│   │   └── Validators/                   # FluentValidation
│   │       ├── CreateFormValidator.cs
│   │       └── SubmitResponseValidator.cs
│   │
│   ├── FlexiCore.Domain/                 # 領域模型
│   │   ├── Entities/
│   │   │   ├── FormDefinition.cs
│   │   │   ├── FormField.cs
│   │   │   ├── FormResponse.cs
│   │   │   └── Tenant.cs
│   │   └── Enums/
│   │       └── FieldType.cs
│   │
│   └── FlexiCore.Infrastructure/         # 資料存取層
│       ├── Repositories/
│       │   ├── FormRepository.cs
│       │   ├── ResponseRepository.cs
│       │   └── TenantRepository.cs
│       └── MongoDB/
│           └── MongoDbContext.cs
│
├── tests/
│   ├── FlexiCore.UnitTests/              # xUnit 單元測試
│   └── FlexiCore.IntegrationTests/       # xUnit 整合測試（打真實 MongoDB）
│
├── frontend/                             # Vue 3
│   ├── src/
│   │   ├── views/
│   │   │   ├── auth/
│   │   │   │   └── LoginView.vue
│   │   │   ├── dashboard/
│   │   │   │   └── DashboardView.vue
│   │   │   ├── forms/
│   │   │   │   ├── FormBuilderView.vue   # 拖拉式表單設計器
│   │   │   │   └── FormListView.vue
│   │   │   ├── public/
│   │   │   │   └── FormFillView.vue      # 填寫者公開介面
│   │   │   └── responses/
│   │   │       └── ResponseListView.vue  # 查看回應
│   │   ├── stores/                       # Pinia
│   │   │   ├── auth.ts
│   │   │   ├── form.ts
│   │   │   └── response.ts
│   │   ├── composables/
│   │   │   └── useSignalR.ts             # SignalR 即時連線
│   │   └── router/
│   │       └── index.ts
│   └── package.json
│
├── jenkins/
│   └── Jenkinsfile                       # Jenkins Pipeline（主要 CI/CD）
├── .github/
│   └── workflows/
│       └── ci.yml                        # GitHub Actions（學習用途）
├── traefik/
│   └── traefik.yml                       # Traefik 靜態設定（備用）
├── docker-compose.yml                    # 生產環境（含 Traefik + SSL）
├── docker-compose.override.yml           # 本地開發（lvh.me，無 SSL）
├── CLAUDE.md
└── PLAN.md
```

---

## 六、API 端點設計

### 認證
```
POST   /api/auth/register          # 租戶註冊
POST   /api/auth/login             # 登入，回傳 JWT
POST   /api/auth/refresh           # 刷新 Token
```

### 表單管理（需 JWT，tenantId 從 Subdomain 自動解析）
```
GET    /api/forms                       # 取得所有表單
POST   /api/forms                       # 建立新表單
GET    /api/forms/{formId}              # 取得單一表單
PUT    /api/forms/{formId}              # 更新表單
DELETE /api/forms/{formId}              # 刪除表單
POST   /api/forms/{formId}/publish      # 發佈表單
```

### 表單填寫（公開，透過 Subdomain 識別租戶）
```
GET    /api/public/forms/{formId}                    # 取得公開表單結構
POST   /api/public/forms/{formId}/submit             # 提交回應
```

### 回應查看（需 JWT）
```
GET    /api/forms/{formId}/responses    # 取得所有回應
GET    /api/responses/{respId}          # 取得單一回應
```

### SignalR Hub
```
/hubs/responses    # 即時推播新回應通知給租戶後台
```

---

## 七、驗證策略

### 前端（vee-validate + zod）
- 表單欄位格式即時驗證
- 提交前整體驗證
- 動態依表單定義產生驗證規則

### 後端（FluentValidation）
- DTO 欄位格式驗證
- 業務規則驗證（如：表單是否屬於此租戶）
- 動態依 FormDefinition 驗證回應 data 欄位

---

## 八、即時功能（SignalR）

填寫者提交 → API 儲存 MongoDB → 推播至 ResponseHub → 租戶後台即時顯示新回應

---

## 九、測試策略（CLAUDE.md 規範）

### Unit Test（FlexiCore.UnitTests）
- Application Layer：Command / Query Handler 邏輯
- Domain 邏輯：欄位驗證規則、資料轉換

### Integration Test（FlexiCore.IntegrationTests）
- 打真實 MongoDB（Testcontainers 或本地 MongoDB）
- API 端點完整流程測試
- 多租戶資料隔離驗證

---

## 十、CI/CD 流程

### Jenkins（主要，正式流程）
```
Jenkinsfile Pipeline：
1. Checkout
2. dotnet restore
3. dotnet build --configuration Release
4. dotnet test（Unit + Integration）
5. OWASP Dependency-Check 弱點掃描
6. docker build（建構 Image）
7. docker-compose up（部署）
```

### GitHub Actions（學習用途，並行存在）
```yaml
# .github/workflows/ci.yml
# 執行相同的 build + test 流程，用於理解 GitHub Actions 語法與行為
```

---

## 十一、Docker 部署

### docker-compose.yml（生產環境，含 Traefik）
```yaml
services:
  traefik:
    image: traefik:v3
    command:
      - "--providers.docker=true"
      - "--providers.docker.exposedbydefault=false"
      - "--entrypoints.web.address=:80"
      - "--entrypoints.websecure.address=:443"
      - "--certificatesresolvers.le.acme.dnschallenge=true"
      - "--certificatesresolvers.le.acme.email=${ACME_EMAIL}"
      - "--certificatesresolvers.le.acme.storage=/letsencrypt/acme.json"
    ports:
      - "80:80"
      - "443:443"
    volumes:
      - "/var/run/docker.sock:/var/run/docker.sock:ro"
      - "letsencrypt:/letsencrypt"

  api:
    build: ./src/FlexiCore.Api
    expose: ["8080"]
    environment:
      - MongoDB__ConnectionString=mongodb://mongo:27017
      - Jwt__Secret=${JWT_SECRET}
    labels:
      - "traefik.enable=true"
      # Wildcard subdomain → API
      - "traefik.http.routers.api.rule=HostRegexp(`{tenant:[a-z0-9]+}.app.com`)"
      - "traefik.http.routers.api.entrypoints=websecure"
      - "traefik.http.routers.api.tls.certresolver=le"
    depends_on:
      - mongo

  frontend:
    build: ./frontend
    expose: ["80"]
    labels:
      - "traefik.enable=true"
      - "traefik.http.routers.frontend.rule=Host(`app.com`)"
      - "traefik.http.routers.frontend.entrypoints=websecure"
      - "traefik.http.routers.frontend.tls.certresolver=le"

  mongo:
    image: mongo:7
    volumes:
      - mongo_data:/data/db

volumes:
  mongo_data:
  letsencrypt:
```

### docker-compose.override.yml（本地開發，使用 lvh.me）
```yaml
# 本地開發：tenantA.lvh.me:80 自動解析至 127.0.0.1，免改 hosts 檔
services:
  traefik:
    command:
      - "--providers.docker=true"
      - "--providers.docker.exposedbydefault=false"
      - "--entrypoints.web.address=:80"
      # 本地不需要 HTTPS / Let's Encrypt
    ports:
      - "80:80"

  api:
    labels:
      - "traefik.enable=true"
      - "traefik.http.routers.api.rule=HostRegexp(`{tenant:[a-z0-9]+}.lvh.me`)"
      - "traefik.http.routers.api.entrypoints=web"

  frontend:
    labels:
      - "traefik.enable=true"
      - "traefik.http.routers.frontend.rule=Host(`lvh.me`)"
      - "traefik.http.routers.frontend.entrypoints=web"
```

> 本地開發直接執行 `docker-compose up`，瀏覽器開 `tenantA.lvh.me` 即可。
> 生產只需調整 `ACME_EMAIL` 和 domain，Traefik 自動申請 Wildcard SSL。
> 部署目標：任何支援 Docker 的環境（本機、VPS、雲端均可，不強制使用雲端托管服務）

---

## 十二、MVP 開發順序

```
Phase 1：基礎建設
  [ ] 專案結構建立（.NET 10 + Vue 3）
  [ ] MongoDB 連線 + Repository 模式
  [ ] JWT 認證系統
  [ ] 租戶註冊 / 登入

Phase 2：核心功能
  [ ] 表單定義 CRUD API
  [ ] 表單設計器 UI（拖拉欄位）
  [ ] 表單發佈（產生公開連結）
  [ ] 填寫者公開提交介面

Phase 3：查看與即時
  [ ] 回應資料查看介面
  [ ] SignalR 即時新回應通知
  [ ] Wildcard Index 查詢驗證

Phase 4：品質保證
  [ ] xUnit 單元測試覆蓋
  [ ] xUnit 整合測試
  [ ] Jenkins Pipeline 建置
  [ ] GitHub Actions 學習流程建置
  [ ] OWASP 弱點掃描接入

Phase 5（後續保留）：進階功能
  - 條件顯示邏輯（if A = X, show field B）
  - 檔案上傳（需 MinIO 或 S3）
  - Email 通知
  - CSV / Excel 匯出
  - 圖表分析
  - Webhook 推送
```

---

## 十三、Git 分支策略（CLAUDE.md 規範）

```
main     ← 最終版本（只接受來自 develop 的 PR）
develop  ← 開發主分支
feature/form-builder
feature/auth-jwt
feature/signalr-hub
feature/wildcard-index
```

Commit 訊息格式：
```
feat: 新增表單設計器拖拉功能
fix: 修正多租戶資料隔離查詢條件
test: 新增表單提交整合測試
ci: 新增 Jenkins Pipeline 流程
```
